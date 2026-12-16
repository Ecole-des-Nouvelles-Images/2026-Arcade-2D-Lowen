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
        if (_previousSelectedGameObject != _eventSystem.currentSelectedGameObject)
            Tween();
            
        _previousSelectedGameObject = _eventSystem.currentSelectedGameObject;
    }

    private void Tween()
    {
        _seq.Join(transform.DOMove(_eventSystem.currentSelectedGameObject.transform.position, 0.25f).SetEase(Ease.OutQuint));
    }
}
