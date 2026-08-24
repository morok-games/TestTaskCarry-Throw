using System;
using Mirror;
using UnityEngine;
using VContainer;

public class CharacterNetwork : NetworkBehaviour, ICharacterNetwork, IActor
{
    [SerializeField] private Transform carryPoint;

    public Transform CarryPoint => carryPoint;

    private IPlayerCarryService _playerCarryService;

    [Inject]
    private void Construct(IPlayerCarryService playerCarryService)
    {
        _playerCarryService = playerCarryService;
    }

    [SyncVar(hook = nameof(OnCarriedByChanged))] private uint carriedByNetId;
    [SyncVar] private uint carryingNetId;

    public event Action<CharacterNetwork> onCarriedByChanged;
    public event Action<Vector3> onThrow;

    [SyncVar] private double lastThrownTimeStamp;

    public bool IsCarrying => carryingNetId != 0;
    public bool IsCarried => carriedByNetId != 0;
    public bool IsMine => isLocalPlayer;

    // IActor
    public uint NetId => netId;
    public Vector3 Position => transform.position;
    public uint CarryingNetId { get => carryingNetId; set => carryingNetId = value; }
    public uint CarriedByNetId { get => carriedByNetId; set => carriedByNetId = value; }
    public double LastThrownTime { get => lastThrownTimeStamp; set => lastThrownTimeStamp = value; }
    public bool HasCarryTarget() => FindNearestPlayer() != null;

    public void RequestCarry() => CmdRequestCarry();
    public void RequestThrow() => CmdRequestThrow();

    public CharacterNetwork FindNearestPlayer()
    {
        CharacterNetwork nearest = null;
        float nearestDistance = float.MaxValue;

        var spawned = NetworkServer.active ? NetworkServer.spawned : NetworkClient.spawned;

        foreach (NetworkIdentity identity in spawned.Values)
        {
            if (!identity.TryGetComponent(out CharacterNetwork candidate)) continue;
            if (!_playerCarryService.ValidateCarryRequest(this, candidate, NetworkTime.time)) continue;

            float distance = Vector3.Distance(transform.position, candidate.transform.position);
            if (distance >= nearestDistance) continue;

            nearestDistance = distance;
            nearest = candidate;
        }

        return nearest;
    }

    [Command]
    private void CmdRequestCarry()
    {
        CharacterNetwork target = FindNearestPlayer();

        if (_playerCarryService.ValidateCarryRequest(this, target, NetworkTime.time))
        {
            _playerCarryService.ApplyCarry(this, target);
        }
    }

    [Command]
    private void CmdRequestThrow()
    {
        NetworkServer.spawned.TryGetValue(carryingNetId, out NetworkIdentity targetIdentity);

        if (targetIdentity == null ||
            !targetIdentity.TryGetComponent(out CharacterNetwork target))
        {
            carryingNetId = 0;
            return;
        }

        if (!_playerCarryService.ValidateThrowRequest(this, target))
        {
            return;
        }

        _playerCarryService.ApplyThrow(this, target, NetworkTime.time);

        Vector3 velocity = _playerCarryService.CalculateThrowVelocity(transform.forward);
        target.TargetApplyThrow(target.connectionToClient, velocity);
    }

    [TargetRpc]
    private void TargetApplyThrow(NetworkConnectionToClient _, Vector3 velocity)
    {
        onThrow?.Invoke(velocity);
    }

    private void OnCarriedByChanged(uint _, uint newValue)
    {
        CharacterNetwork carrier = null;

        if (newValue != 0 &&
            NetworkClient.spawned.TryGetValue(newValue, out NetworkIdentity carrierIdentity))
        {
            carrierIdentity.TryGetComponent(out carrier);
        }

        onCarriedByChanged?.Invoke(carrier);
    }

    public void ServerReleaseCarryOnDisconnect()
    {
        if (!NetworkServer.active) return;

        uint partnerNetId = carryingNetId != 0 ? carryingNetId : carriedByNetId;
        if (partnerNetId == 0) return;

        if (!NetworkServer.spawned.TryGetValue(partnerNetId, out NetworkIdentity partnerIdentity)) return;
        if (!partnerIdentity.TryGetComponent(out CharacterNetwork partner)) return;

        _playerCarryService.ReleaseCarry(this, partner);
    }
}
