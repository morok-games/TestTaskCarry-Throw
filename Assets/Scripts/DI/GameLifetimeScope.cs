using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] GameConfig gameConfig;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(gameConfig).AsSelf();
        builder.Register<ICharacterInput, CharacterInput>(Lifetime.Singleton);
        builder.Register<IPlayerCarryService, PlayerCarryService>(Lifetime.Singleton);
        builder.Register<IPlayerMovementValidator, PlayerMovementValidator>(Lifetime.Singleton);
        builder.Register<IPlayerNotificationService, PlayerNotificationService>(Lifetime.Singleton);
    }
}
