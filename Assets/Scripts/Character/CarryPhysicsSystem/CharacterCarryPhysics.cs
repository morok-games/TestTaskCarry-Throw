using UnityEngine;
using VContainer;

public class CharacterCarryPhysics : IPlayerCarryPhysics
{
    private readonly Rigidbody _rigidbody;
    private readonly CapsuleCollider _capsule;

    private CharacterNetwork _playerNetwork;
    private CharacterNetwork _carrier;

    public CharacterCarryPhysics(Rigidbody rigidbody, CapsuleCollider capsule)
    {
        _rigidbody = rigidbody;
        _capsule = capsule;
    }

    [Inject]
    private void Construct(CharacterNetwork playerNetwork)
    {
        _playerNetwork = playerNetwork;
        _playerNetwork.onCarriedByChanged += OnCarried;
        _playerNetwork.onThrow += OnThrow;
    }

    public void TickLate()
    {
        if (_carrier == null) return;
        if (_carrier.CarryPoint == null) return;

        _rigidbody.transform.SetPositionAndRotation(
            _carrier.CarryPoint.position,
            _carrier.transform.rotation);
    }

    private void OnThrow(Vector3 velocity)
    {
        _rigidbody.isKinematic = false;
        _rigidbody.useGravity = true;
        _rigidbody.linearVelocity = velocity;
    }

    private void OnCarried(CharacterNetwork newCarrier)
    {
        _carrier = newCarrier;
        bool carried = _carrier != null;

        if (_capsule != null) _capsule.enabled = !carried;

        _rigidbody.useGravity = !carried;
        _rigidbody.isKinematic = carried;

        if (carried && !_rigidbody.isKinematic)
        {
            _rigidbody.linearVelocity = Vector3.zero;
        }
    }
}
