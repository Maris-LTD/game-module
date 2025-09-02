
namespace HoleBox.Systems.Events
{
    using VContainer;
    using VContainer.Unity;
    using UnityEngine;

    public abstract class EventSystemInstaller : IInstaller
    {
        public abstract void Install(IContainerBuilder builder);
        
        protected void RegisterSignal<T>(EventScope scope, GameObject gameObject = null)
        {
            SignalRegistry.RegisterSignal<T>(scope, gameObject);
        }
    }

    public class ProjectEventInstaller : EventSystemInstaller
    {
        public override void Install(IContainerBuilder builder)
        {
            builder.Register(container => new EventBus(container), Lifetime.Singleton)
                .As<IEventBus, IGlobalEventBus>();

            RegisterProjectSignals();
        }

        private void RegisterProjectSignals()
        {
            RegisterSignal<StartGameEvent>(EventScope.Project);
            RegisterSignal<ReturnHomeEvent>(EventScope.Project);
            RegisterSignal<AddBoosterNumberEvent>(EventScope.Project);
            RegisterSignal<UseBoosterEvent>(EventScope.Project);
            RegisterSignal<AddExtraSlotEvent>(EventScope.Project);
            RegisterSignal<UseRainbowHoleEvent>(EventScope.Project);
            RegisterSignal<UseUfoBoosterEvent>(EventScope.Project);
            RegisterSignal<CompleteBoosterEvent>(EventScope.Project);
        }
    }

    public class SceneEventInstaller : EventSystemInstaller
    {
        public override void Install(IContainerBuilder builder)
        {
            builder.Register(container => new EventBus(container, EventScope.Scene), Lifetime.Scoped)
                .As<IEventBus, IInstanceEventBus>();

            RegisterSceneSignals();
        }

        private void RegisterSceneSignals()
        {
            RegisterSignal<CameraSizeSetCompletedEvent>(EventScope.Scene);
            RegisterSignal<SelectStickManEvent>(EventScope.Scene);
        }
    }

    public class GameObjectEventInstaller : EventSystemInstaller
    {
        private readonly GameObject _gameObject;

        public GameObjectEventInstaller(GameObject gameObject)
        {
            _gameObject = gameObject;
        }

        public override void Install(IContainerBuilder builder)
        {
            builder.Register(container => new EventBus(container, EventScope.GameObject, _gameObject), Lifetime.Transient)
                .As<IEventBus, IInstanceEventBus>();

            RegisterGameObjectSignals();
        }

        private void RegisterGameObjectSignals()
        {
        }
    }

    public static class GameObjectEventInstallerFactory
    {
        public static GameObjectEventInstaller Create(GameObject gameObject)
        {
            return new GameObjectEventInstaller(gameObject);
        }
    }

    public static class EventSystemInstallerExtensions
    {
        public static void AddProjectEventSystem(this IContainerBuilder builder)
        {
            builder.Register<ProjectEventInstaller>(Lifetime.Singleton);
        }

        public static void AddSceneEventSystem(this IContainerBuilder builder)
        {
            builder.Register<SceneEventInstaller>(Lifetime.Scoped);
        }

        public static void AddGameObjectEventSystem(this IContainerBuilder builder, GameObject gameObject)
        {
            builder.Register<GameObjectEventInstaller>(Lifetime.Transient);
        }
    }
}
