using VContainer;
using VContainer.Unity;
using UnityEngine;

public class PlayerLifetimeScope : LifetimeScope
{
    [SerializeField] CharacterNetwork characterNetwork;
    [SerializeField] Rigidbody rigidbody;
    [SerializeField] CapsuleCollider capsuleCollider;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(characterNetwork).AsSelf().As<ICharacterNetwork>();
        builder.RegisterInstance(rigidbody);
        builder.RegisterInstance(capsuleCollider);
        builder.Register<ICharacterMovement, CharacterMovement>(Lifetime.Scoped);
        builder.Register<IPlayerCarryPhysics, CharacterCarryPhysics>(Lifetime.Scoped);
    }
}
