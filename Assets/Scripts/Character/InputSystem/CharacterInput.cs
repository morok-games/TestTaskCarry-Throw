using UnityEngine;

public class CharacterInput : ICharacterInput
{
    private readonly InputActions _actions;

    public CharacterInput()
    {
        _actions = new InputActions();
        _actions.Enable();
    }

    public Vector2 CharacterMove => _actions.Character.Move.ReadValue<Vector2>();

    public bool Action => _actions.Character.Action.WasPressedThisFrame();

    public Vector2 MouseDelta => _actions.Character.Look.ReadValue<Vector2>();
}
