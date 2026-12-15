using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectionUI : MonoBehaviour
{
    private EventSystem _eventSystem;

    private Sequence _seq;

    private GameObject _previousSelectedGameObject;

    private void Start()
    {
        _eventSystem = EventSystem.current;
        _seq = DOTween.Sequence();
    }

    private void Update()
    {
        _previousSelectedGameObject = _eventSystem.currentSelectedGameObject;
            
        
        _seq.Join(transform.DOMove(_eventSystem.currentSelectedGameObject.transform.position, 0.1f).SetEase(Ease.InCirc));
        
        //transform.position = _eventSystem.currentSelectedGameObject.transform.position;
    }
}
