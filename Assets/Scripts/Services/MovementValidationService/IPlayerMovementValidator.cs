using UnityEngine;

public interface IPlayerMovementValidator
{
    /// <summary>
    /// Decides whether a position an owner client reported is one that player could
    /// plausibly have reached since the last position the server accepted from it.
    /// </summary>
    public bool ValidatePositionUpdate(
        Vector3 lastAcceptedPosition,
        Vector3 proposedPosition,
        double elapsedSeconds);
}
