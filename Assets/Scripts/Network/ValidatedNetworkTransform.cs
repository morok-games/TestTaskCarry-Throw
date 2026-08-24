using Mirror;
using UnityEngine;
using VContainer;

// The transform stays client-authoritative so the owner keeps a lag-free feel, but the
// server stops taking what arrives at face value: every client position update is run
// past IPlayerMovementValidator before it is allowed into the snapshot buffer, and a
// client that insists on an impossible position is snapped back to the server's truth.
public class ValidatedNetworkTransform : NetworkTransformReliable
{
    private IPlayerMovementValidator _validator;
    private GameConfig _config;
    private CharacterNetwork _character;

    private Vector3 _lastAcceptedPosition;
    private double _lastAcceptedTime;
    private double _lastCorrectionTime;

    [Inject]
    private void Construct(IPlayerMovementValidator validator, GameConfig config)
    {
        _validator = validator;
        _config = config;
    }

    protected override void Awake()
    {
        base.Awake();
        TryGetComponent(out _character);
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        AcceptPosition(GetPosition());
    }

    protected override void OnClientToServerSync(Vector3? position, Quaternion? rotation, Vector3? scale)
    {
        if (position.HasValue && _validator != null)
        {
            // while carried, the server derives the position from the carry point every
            // frame - client updates are dropped outright, and the baseline follows the
            // carry point so the release is not mistaken for a teleport
            if (_character != null && _character.IsCarried)
            {
                serverSnapshots.Clear();
                AcceptPosition(GetPosition());
                return;
            }

            double now = NetworkTime.localTime;

            if (!_validator.ValidatePositionUpdate(
                    _lastAcceptedPosition, position.Value, now - _lastAcceptedTime))
            {
                CorrectClient(now);
                return;
            }

            _lastAcceptedPosition = position.Value;
            _lastAcceptedTime = now;
        }

        base.OnClientToServerSync(position, rotation, scale);
    }

    protected override void OnTeleport(Vector3 destination)
    {
        base.OnTeleport(destination);

        if (isServer) AcceptPosition(destination);
    }

    protected override void OnTeleport(Vector3 destination, Quaternion rotation)
    {
        base.OnTeleport(destination, rotation);

        if (isServer) AcceptPosition(destination);
    }

    private void AcceptPosition(Vector3 position)
    {
        _lastAcceptedPosition = position;
        _lastAcceptedTime = NetworkTime.localTime;
    }

    // rejecting is enough to keep the bad position out of the game state; the teleport
    // only exists to pull an offending client back in line, so it is rate limited
    private void CorrectClient(double now)
    {
        if (now - _lastCorrectionTime < _config.positionCorrectionInterval) return;

        _lastCorrectionTime = now;
        RpcTeleport(_lastAcceptedPosition);
    }
}
