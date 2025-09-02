# Event System Scope Documentation

## Tổng quan
Hệ thống Event Bus đã được refactor để hỗ trợ 3 scope phân cấp:
- **Project Scope**: Global scope cho toàn bộ game
- **Scene Scope**: Scope cho từng scene
- **GameObject Scope**: Scope cho GameObject với hierarchy inheritance

## Scope Hierarchy & Message Flow

### Quy tắc truyền message:
```
Project Scope → Scene Scope → GameObject Scope → Child GameObject
```

**Lưu ý quan trọng**: 
- Chỉ có thể publish từ scope cao hơn xuống scope thấp hơn
- GameObject scope có hierarchy inheritance: child có thể nhận event từ parent, nhưng parent KHÔNG thể nhận event từ child

## Cách sử dụng

### 1. Setup VContainer

#### Project Scope (RootLifetimeScope):
```csharp
public class ProjectLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // Thêm Project Event System
        builder.AddProjectEventSystem();
        
        // Các dependency khác...
    }
}
```

#### Scene Scope (SceneLifetimeScope):
```csharp
public class SceneLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // Thêm Scene Event System
        builder.AddSceneEventSystem();
        
        // Các dependency khác...
    }
}
```

#### GameObject Scope:
```csharp
public class GameObjectLifetimeScope : LifetimeScope
{
    [SerializeField] private GameObject targetGameObject;
    
    protected override void Configure(IContainerBuilder builder)
    {
        // Thêm GameObject Event System
        builder.AddGameObjectEventSystem(targetGameObject);
        
        // Các dependency khác...
    }
}
```

### 2. Sử dụng EventBus

#### Inject và Subscribe:
```csharp
public class MyComponent : MonoBehaviour
{
    [Inject] private IEventBus _eventBus;
    
    private void Start()
    {
        // Subscribe event
        _eventBus.Subscribe<StartGameEvent>(OnStartGame);
    }
    
    private void OnDestroy()
    {
        // Unsubscribe khi destroy
        _eventBus.Unsubscribe<StartGameEvent>(OnStartGame);
    }
    
    private void OnStartGame(StartGameEvent startEvent)
    {
        Debug.Log("Game started!");
    }
}
```

#### Publish Event:
```csharp
public void PublishMyEvent()
{
    var myEvent = new StartGameEvent(true);
    _eventBus.Publish(myEvent);
}
```

## Signal Registration

### Tự động theo Installer:
Signals được tự động register theo scope khi sử dụng installer tương ứng:

- **ProjectEventInstaller**: Register signals với Project scope
- **SceneEventInstaller**: Register signals với Scene scope  
- **GameObjectEventInstaller**: Register signals với GameObject scope

### Ví dụ Signal Registration:
```csharp
// Trong ProjectEventInstaller
RegisterSignal<StartGameEvent>(EventScope.Project);
RegisterSignal<ReturnHomeEvent>(EventScope.Project);

// Trong SceneEventInstaller  
RegisterSignal<CameraSizeSetCompletedEvent>(EventScope.Scene);
RegisterSignal<SelectStickManEvent>(EventScope.Scene);

// Trong GameObjectEventInstaller
RegisterSignal<LocalGameObjectEvent>(EventScope.GameObject);
```

## Hierarchy Inheritance

### GameObject Scope:
- Khi GameObject A (parent) publish event, GameObject B (child) có thể nhận được nếu đã subscribe
- Khi GameObject B (child) publish event, GameObject A (parent) KHÔNG thể nhận được (dù có subscribe)

### Ví dụ:
```csharp
// Parent GameObject
public class ParentObject : MonoBehaviour
{
    [Inject] private IEventBus _eventBus;
    
    public void PublishToChildren()
    {
        var eventData = new LocalEvent("Hello from parent");
        _eventBus.Publish(eventData); // Child objects sẽ nhận được
    }
}

// Child GameObject  
public class ChildObject : MonoBehaviour
{
    [Inject] private IEventBus _eventBus;
    
    private void Start()
    {
        _eventBus.Subscribe<LocalEvent>(OnLocalEvent);
    }
    
    private void OnLocalEvent(LocalEvent eventData)
    {
        Debug.Log($"Child received: {eventData.Message}"); // Sẽ nhận được
    }
    
    public void PublishToParent()
    {
        var eventData = new LocalEvent("Hello from child");
        _eventBus.Publish(eventData); // Parent object sẽ KHÔNG nhận được
    }
}
```

## Best Practices

### 1. Scope Selection:
- Sử dụng **Project Scope** cho events global (game start, settings change)
- Sử dụng **Scene Scope** cho events liên quan đến scene (level complete, scene transition)
- Sử dụng **GameObject Scope** cho events local (object interaction, local state change)

### 2. Memory Management:
- Luôn unsubscribe events trong OnDestroy
- Sử dụng GameObject scope cho temporary objects
- Tránh subscribe events global không cần thiết

### 3. Performance:
- Events được cache để tránh resolve lại từ container
- Sử dụng struct cho event data khi có thể
- Tránh publish events quá thường xuyên

## Troubleshooting

### Common Issues:

1. **Event không được nhận**:
   - Kiểm tra scope hierarchy
   - Đảm bảo signal đã được register đúng scope
   - Kiểm tra GameObject hierarchy cho GameObject scope

2. **Event được nhận nhiều lần**:
   - Kiểm tra duplicate subscription
   - Đảm bảo unsubscribe đúng cách

3. **Performance issues**:
   - Kiểm tra số lượng events được publish
   - Sử dụng appropriate scope thay vì global scope

### Debug Logs:
Hệ thống có logging chi tiết để debug:
- Scope mismatch warnings
- Subscription errors
- Publish failures
