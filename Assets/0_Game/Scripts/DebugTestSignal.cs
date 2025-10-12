using GameModules.Systems.Events;
using GameModules.Systems.Events.Demo;
using UnityEngine;
using VContainer;

public class DebugTestSignal : MonoBehaviour
{
    [Inject]
    private IGlobalEventBus _globalEventBus;
    
    private void Start()
    {
        _globalEventBus.Subscribe<TestClickSignal>(OnTestClickSignal);
    }
    
    private void OnTestClickSignal(TestClickSignal signal)
    {
        Debug.Log("Received TestClickSignal!");
    }
}
