public abstract class CharacterState
{
    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void Tick() { }
    public virtual void TickFixed() { }
    public virtual void TickLate() { }
}
