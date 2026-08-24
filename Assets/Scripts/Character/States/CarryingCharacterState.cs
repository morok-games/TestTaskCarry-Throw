public class CarryingCharacterState : CharacterState
{
    private readonly ICharacterNetwork _network;
    private readonly ICharacterInput _input;
    private readonly IPlayerNotificationService _notificationService;
    private readonly ICharacterMovement _movement;

    public CarryingCharacterState(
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

    public override void Enter()
    {
        if (!_network.IsMine) return;

        _notificationService.SetText("Press E to throw");
    }

    public override void Tick()
    {
        if (!_network.IsMine) return;

        if (_input.Action) _network.RequestThrow();

        _movement.Tick();
    }

    public override void TickFixed()
    {
        if (!_network.IsMine) return;

        _movement.TickFixed();
    }
}
