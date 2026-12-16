using System;
using System.Collections.Generic;
using TMPro;
using UI.WIP;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TaskBar : MonoBehaviour
{
    private EventSystem _eventSystem;
    [SerializeField] private MenuManager2 _menuManager;

    [SerializeField] private RectTransform _BButton;
    
    [SerializeField] private TextMeshProUGUI _AText;
    
    private List<string> AText = new ();

    private void Start()
    {
        _eventSystem = EventSystem.current;
        AText.Add("Start game");
        AText.Add("Quit");
        AText.Add("Confirm");
    }

    private void Update()
    {
        _BButton.gameObject.SetActive(_menuManager._backButton != null);
        
        if (_eventSystem.currentSelectedGameObject.name == "PlayButton")
            _AText.text = AText[0];
        else if (_eventSystem.currentSelectedGameObject.name == "LeaveButton")
            _AText.text = AText[1];
        else 
            _AText.text = AText[2];
    }
}
