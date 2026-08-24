public class CarriedCharacterState : CharacterState
{
    private readonly ICharacterNetwork _network;
    private readonly IPlayerNotificationService _notificationService;
    private readonly IPlayerCarryPhysics _carryPhysics;

    public CarriedCharacterState(
        ICharacterNetwork network,
        IPlayerNotificationService notificationService,
        IPlayerCarryPhysics carryPhysics)
    {
        _network = network;
        _notificationService = notificationService;
        _carryPhysics = carryPhysics;
    }

    public override void Enter()
    {
        if (!_network.IsMine) return;

        _notificationService.SetText(string.Empty);
    }

    public override void TickLate()
    {
        _carryPhysics.TickLate();
    }
}
