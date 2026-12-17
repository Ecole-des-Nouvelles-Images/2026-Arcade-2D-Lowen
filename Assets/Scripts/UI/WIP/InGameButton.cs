using UnityEngine;
using UnityEngine.EventSystems;

public class InGameButton : MonoBehaviour
{
    private EventSystem _eventSystem;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _eventSystem = EventSystem.current;
    }

    // Update is called once per frame
    void Update()
    {
        if (_eventSystem.currentSelectedGameObject == gameObject)
        {
            
        }
    }
}
