using UnityEngine;

public interface ICharacterInput
{
    public Vector2 CharacterMove { get; }
    public bool Action { get; }
    public Vector2 MouseDelta { get; }
}
