using GameModules.Systems.Events;
using GameModules.Systems.Events.Demo;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class TestButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    
    [Inject]
    private IGlobalEventBus _globalEventBus;

    private void Awake()
    {
        _button.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        _globalEventBus.Publish(new TestClickSignal());
    }
}
