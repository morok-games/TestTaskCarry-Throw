using UnityEngine;
using VContainer;

public class CharacterMovement : ICharacterMovement
{
    private readonly Rigidbody _rigidbody;
    private readonly GameConfig _config;

    private  ICharacterInput _input;
    private float _mouseXAccumulator;

    [Inject]
    private void Construct(ICharacterInput input)
    {
        _input = input;
    }

    public CharacterMovement(Rigidbody rigidbody, GameConfig config)
    {
        _rigidbody = rigidbody;
        _config = config;
    }

    public void Tick()
    {
        _mouseXAccumulator += _input.MouseDelta.x;
    }

    public void TickFixed()
    {
        float mouseX = _mouseXAccumulator;
        _mouseXAccumulator = 0f;

        Move(_input.CharacterMove, Time.fixedDeltaTime);
        Rotate(mouseX, Time.fixedDeltaTime);
    }

    private void Move(Vector2 input, float deltaTime)
    {
        if (input.sqrMagnitude < 0.0001f) return;

        Vector3 localDirection = new Vector3(input.x, 0f, input.y);
        Vector3 direction = _rigidbody.transform.TransformDirection(localDirection) * _config.moveSpeed;
        Vector3 velocity = _rigidbody.linearVelocity;
        _rigidbody.linearVelocity = new Vector3(direction.x, velocity.y, direction.z);
    }

    private void Rotate(float mouseX, float deltaTime)
    {
        if (Mathf.Approximately(mouseX, 0f)) return;

        float yaw = mouseX * _config.turnSpeed * deltaTime;
        _rigidbody.MoveRotation(_rigidbody.rotation * Quaternion.Euler(0f, yaw, 0f));
    }
}
