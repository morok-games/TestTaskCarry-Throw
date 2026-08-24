using UnityEngine;
public class PlayerMovementValidator : IPlayerMovementValidator
{
    private readonly GameConfig _config;

    public PlayerMovementValidator(GameConfig config)
    {
        _config = config;
    }

    public bool ValidatePositionUpdate(Vector3 lastAcceptedPosition, Vector3 proposedPosition, double elapsedSeconds)
    {
        float allowed = _config.maxValidatedSpeed * (float)elapsedSeconds + _config.positionTolerance;

        return Vector3.Distance(lastAcceptedPosition, proposedPosition) <= allowed;
    }
}
