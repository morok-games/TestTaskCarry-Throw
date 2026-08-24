public class FreeCharacterState : CharacterState
{
    private readonly ICharacterNetwork _network;
    private readonly ICharacterInput _input;
    private readonly IPlayerNotificationService _notificationService;
    private readonly ICharacterMovement _movement;

    public FreeCharacterState(
        ICharacterNetwork network,
        ICharacterInput input,
        IPlayerNotificationService notificationService,
        ICharacterMovement movement)
    {
        _network = network;
        _input = input;
        _notificationService = notificationService;
        _movement = movement;
    }

    public override void Exit()
    {
        if (!_network.IsMine) return;

        _notificationService.SetText(string.Empty);
    }

    public override void Tick()
    {
        if (!_network.IsMine) return;

        bool hasTarget = _network.HasCarryTarget();
        _notificationService.SetText(hasTarget ? "Press E to carry" : string.Empty);

        if (hasTarget && _input.Action) _network.RequestCarry();

        _movement.Tick();
    }

    public override void TickFixed()
    {
        if (!_network.IsMine) return;

        _movement.TickFixed();
    }
}
