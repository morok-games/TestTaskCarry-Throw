using UnityEngine;
using VContainer;

public class PlayerController : MonoBehaviour
{
    private ICharacterNetwork _network;

    private CharacterState _freeState;
    private CharacterState _carryingState;
    private CharacterState _carriedState;
    private CharacterState _currentState;

    [Inject]
    private void Construct(
        ICharacterNetwork network,
        ICharacterInput input,
        ICharacterMovement movement,
        IPlayerNotificationService notificationService,
        IPlayerCarryPhysics carryPhysics)
    {
        _network = network;

        _freeState = new FreeCharacterState(network, input, notificationService, movement);
        _carryingState = new CarryingCharacterState(network, input, notificationService, movement);
        _carriedState = new CarriedCharacterState(network, notificationService, carryPhysics);

        _currentState = _freeState;
    }

    private void Update()
    {
        SetState(ResolveState());
        _currentState.Tick();
    }

    private void FixedUpdate()
    {
        _currentState.TickFixed();
    }

    private void LateUpdate()
    {
        _currentState.TickLate();
    }

    private CharacterState ResolveState()
    {
        if (_network.IsCarried) return _carriedState;
        if (_network.IsCarrying) return _carryingState;
        return _freeState;
    }

    private void SetState(CharacterState nextState)
    {
        if (_currentState == nextState) return;

        _currentState?.Exit();
        _currentState = nextState;
        _currentState.Enter();
    }
}
