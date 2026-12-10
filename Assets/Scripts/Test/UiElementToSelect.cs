using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiElementToSelect : MonoBehaviour
{
    [SerializeField] private EventSystem _eventSystem;
    [SerializeField] private Selectable elementToSelect;

    private void Start()
    {
        _eventSystem = GameObject.Find("EventSystem").GetComponent<EventSystem>();
    }

    public void JumpToElement()
    {
        Debug.Log("JumpToElement");
       // if (_eventSystem && elementToSelect)
            _eventSystem.SetSelectedGameObject(elementToSelect.gameObject);
    }
}