# Game Modules - Event System

A high-performance event system based on pub/sub pattern with hierarchical scoping and advanced features for Unity games.

## Features

### Core Features
- **Pub/Sub Pattern**: Clean separation between publishers and subscribers
- **Hierarchical Scoping**: 4 scope levels with inheritance support
- **Message Queuing**: Asynchronous message processing with configurable batch sizes
- **Performance Optimized**: Message pooling, batch processing, and lazy cleanup

### Scope System
1. **Project Scope**: Global events across the entire project
2. **Scene Scope**: Events within the current scene
3. **GameObject Scope**: Events within a GameObject hierarchy (includes children)
4. **Normal Object Scope**: Events for a specific GameObject only (no inheritance)

### Advanced Features
- **Lazy Unsubscription**: Automatic cleanup when GameObjects are destroyed
- **Message Pooling**: Reduces GC pressure by reusing message objects
- **Batch Processing**: Configurable message processing per frame
- **Performance Metrics**: Real-time performance monitoring
- **Message History**: Track message flow for debugging
- **Visual Debugger**: Editor window for real-time monitoring

## Installation

1. Ensure you have VContainer and MessagePipe for VContainer installed
2. Copy the EventSystem folder to your Assets/GameModules directory
3. Add EventBus component to a GameObject in your scene
4. Configure the EventSystem through the inspector

## Quick Start

### 1. Basic Setup

```csharp
// Add EventBus to a GameObject
var eventBus = gameObject.AddComponent<EventBus>();

// Or use VContainer integration
builder.Register<IEventBus>(resolver => eventBus, Lifetime.Singleton);
```

### 2. Define Events

```csharp
[System.Serializable]
public class PlayerHealthChangedEvent
{
    public int PlayerId { get; set; }
    public float OldHealth { get; set; }
    public float NewHealth { get; set; }
}
```

### 3. Subscribe to Events

```csharp
[Inject]
public void Construct(IEventBus eventBus)
{
    // Project scope subscription
    eventBus.Subscribe<PlayerHealthChangedEvent>(OnPlayerHealthChanged);
    
    // Scene scope subscription
    eventBus.Subscribe<PlayerHealthChangedEvent>(OnPlayerHealthChanged, EventScope.Scene);
    
    // GameObject scope subscription (includes children)
    eventBus.Subscribe<PlayerHealthChangedEvent>(OnPlayerHealthChanged, EventScope.GameObject, gameObject);
    
    // Normal object scope subscription (this GameObject only)
    eventBus.Subscribe<PlayerHealthChangedEvent>(OnPlayerHealthChanged, EventScope.NormalObject, gameObject);
}

private void OnPlayerHealthChanged(PlayerHealthChangedEvent evt)
{
    Debug.Log($"Player {evt.PlayerId} health: {evt.OldHealth} -> {evt.NewHealth}");
}
```

### 4. Publish Events

```csharp
var healthEvent = new PlayerHealthChangedEvent
{
    PlayerId = 1,
    OldHealth = 100f,
    NewHealth = 85f
};

// Publish to project scope
eventBus.Publish(healthEvent);

// Publish to scene scope
eventBus.Publish(healthEvent, EventScope.Scene);

// Publish to GameObject scope
eventBus.Publish(healthEvent, EventScope.GameObject, targetGameObject);
```

### 5. Using Scoped Event Bus

```csharp
// Get a scoped event bus
var sceneEventBus = eventBus.GetScope(EventScope.Scene);
var gameObjectEventBus = eventBus.GetScope(EventScope.GameObject, gameObject);

// Use the scoped bus
sceneEventBus.Subscribe<MyEvent>(OnMyEvent);
sceneEventBus.Publish(new MyEvent());
```

## Configuration

### EventBus Inspector Settings

- **Enable Message Queuing**: Enable/disable message queuing
- **Enable Message Pooling**: Enable/disable message pooling
- **Enable History**: Enable/disable message history tracking
- **Enable Performance Metrics**: Enable/disable performance monitoring
- **Max Messages Per Frame**: Maximum messages processed per frame
- **Max History Size**: Maximum number of history entries to keep
- **Max Pool Size**: Maximum size of the message pool

### Performance Tuning

```csharp
// Get system statistics
var stats = eventBus.GetStatistics();
Debug.Log($"Total Subscriptions: {stats.TotalSubscriptions}");
Debug.Log($"Queue Size: {stats.QueueSize}");
Debug.Log($"Pool Reuse Rate: {stats.PoolStatistics.ReuseRate:P1}");
```

## Debugging

### Visual Debugger

Access the Event System Debugger through:
`Window > Game Modules > Event System Debugger`

The debugger provides:
- **Overview**: System statistics and status
- **Subscriptions**: Active event subscriptions
- **Message Queue**: Current queue status
- **History**: Message history and statistics
- **Performance**: Performance metrics and timing
- **Settings**: Debugger configuration

### Console Logging

Enable debug logs in the EventSystemDemo component to see event flow in the console.

## Best Practices

### 1. Event Design
- Keep events simple and focused
- Use structs for small, frequently-used events
- Use classes for complex events with reference types
- Make events serializable for debugging

### 2. Scope Selection
- Use **Project Scope** for global game events
- Use **Scene Scope** for level-specific events
- Use **GameObject Scope** for component communication within hierarchies
- Use **Normal Object Scope** for direct object-to-object communication

### 3. Performance
- Subscribe only to events you need
- Unsubscribe when no longer needed
- Use appropriate scopes to limit event propagation
- Monitor performance metrics in the debugger

### 4. Memory Management
- The system automatically cleans up destroyed GameObjects
- Message pooling reduces GC pressure
- History size is configurable to prevent memory bloat

## Architecture

### Core Components

- **EventBus**: Main event system implementation
- **EventSubscription**: Manages individual subscriptions
- **MessageQueue**: Handles message queuing and processing
- **MessagePool**: Object pooling for messages
- **EventHistory**: Tracks message history for debugging
- **PerformanceMetrics**: Monitors system performance

### Integration

- **VContainer**: Dependency injection support
- **MessagePipe**: Message handling infrastructure
- **Unity**: MonoBehaviour integration for lifecycle management

## Examples

See the `Samples` folder for complete examples:
- **BasicUsage**: Simple event system usage examples
- **AdvancedFeatures**: Advanced features demonstration

## Troubleshooting

### Common Issues

1. **Events not being received**
   - Check scope settings
   - Verify subscription is active
   - Check console for errors

2. **Performance issues**
   - Monitor message queue size
   - Check subscription count
   - Review scope usage

3. **Memory leaks**
   - Ensure proper unsubscription
   - Check GameObject cleanup
   - Monitor pool statistics

### Debug Tips

- Use the Visual Debugger to monitor system state
- Enable debug logging in demo components
- Check console for error messages
- Monitor performance metrics

## Support

For issues and questions:
1. Check the console for error messages
2. Use the Visual Debugger to inspect system state
3. Review the examples in the Samples folder
4. Check Unity console for any compilation errors

## License

This Event System is part of the Game Modules framework and follows the same licensing terms.
