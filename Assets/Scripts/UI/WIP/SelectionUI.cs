using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectionUI : MonoBehaviour
{
    private EventSystem _eventSystem;

    private Sequence _seq;

    private GameObject _previousSelectedGameObject;
    
    private List<string> _buttonsName = new ();

    private void Start()
    {
        _seq = DOTween.Sequence();
        _eventSystem = EventSystem.current;
        _buttonsName.Add("PlayButton");
        _buttonsName.Add("OptionsButton");
        _buttonsName.Add("CreditsButton");
        _buttonsName.Add("LeaveButton");
    }

    private void Update()
    {
        if (_previousSelectedGameObject != _eventSystem.currentSelectedGameObject)
            Tween();
            
        _previousSelectedGameObject = _eventSystem.currentSelectedGameObject;
    }

    private void Tween()
    {
                _seq.Join(transform.DOMove(_eventSystem.currentSelectedGameObject.transform.position, 0.25f).SetEase(Ease.OutQuint));
    }
}
