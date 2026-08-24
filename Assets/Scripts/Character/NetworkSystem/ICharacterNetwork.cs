public interface ICharacterNetwork
{
    public bool IsMine { get; }
    public bool IsCarrying { get; }
    public bool IsCarried { get; }

    /// <summary>Whether a player is close enough and free to be picked up right now.</summary>
    public bool HasCarryTarget();

    public void RequestCarry();
    public void RequestThrow();
}
