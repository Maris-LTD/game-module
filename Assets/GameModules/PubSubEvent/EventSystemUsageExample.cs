namespace HoleBox.Systems.Events
{
    using UnityEngine;
    using VContainer;

    public class EventSystemUsageExample : MonoBehaviour
    {
        [Inject] private IEventBus _eventBus;

        private void Start()
        {
            _eventBus.Subscribe<StartGameEvent>(OnStartGame);
            _eventBus.Subscribe<CameraSizeSetCompletedEvent>(OnCameraSizeSet);
            _eventBus.Subscribe<SelectStickManEvent>(OnSelectStickMan);
        }

        private void OnDestroy()
        {
            _eventBus.Unsubscribe<StartGameEvent>(OnStartGame);
            _eventBus.Unsubscribe<CameraSizeSetCompletedEvent>(OnCameraSizeSet);
            _eventBus.Unsubscribe<SelectStickManEvent>(OnSelectStickMan);
        }

        public void PublishStartGameEvent()
        {
            var startEvent = new StartGameEvent(true);
            _eventBus.Publish(startEvent);
        }

        private void OnStartGame(StartGameEvent startEvent)
        {
            Debug.Log($"[Example] Game started from loading: {startEvent.FromLoading}");
        }

        private void OnCameraSizeSet(CameraSizeSetCompletedEvent cameraEvent)
        {
            Debug.Log($"[Example] Camera size set - Map: {cameraEvent.MapWidth}x{cameraEvent.MapHeight}");
        }

        private void OnSelectStickMan(SelectStickManEvent selectEvent)
        {
            Debug.Log($"[Example] Stick man selected at position: {selectEvent.Position}");
        }
    }

    public class EventSystemContainerSetup
    {
        public static void SetupProjectScope(IContainerBuilder builder)
        {
            builder.AddProjectEventSystem();
        }

        public static void SetupSceneScope(IContainerBuilder builder)
        {
            builder.AddSceneEventSystem();
            
        }

        public static void SetupGameObjectScope(IContainerBuilder builder, GameObject gameObject)
        {
            builder.AddGameObjectEventSystem(gameObject);
            
        }
    }

    public class GameObjectScopeExample : MonoBehaviour
    {
        [Inject] private IEventBus _eventBus;

        private void Start()
        {
            _eventBus.Subscribe<SelectStickManEvent>(OnSelectStickMan);
        }

        private void OnDestroy()
        {
            _eventBus.Unsubscribe<SelectStickManEvent>(OnSelectStickMan);
        }

        private void OnSelectStickMan(SelectStickManEvent selectEvent)
        {
            Debug.Log($"[GameObject] Stick man selected at: {selectEvent.Position}");
        }

        public void PublishLocalEvent()
        {
            var localEvent = new SelectStickManEvent(new Vector2Int(5, 5));
            _eventBus.Publish(localEvent);
        }
    }
}
