using System.Collections.Generic;
using DG.Tweening;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Selection : MonoBehaviour
{
    private EventSystem _eventSystem;

    [SerializeField] private GameObject PlayerColor;
    private Image _playerColorImage;
    [SerializeField] private List<Sprite> Selectable = new ();
    [SerializeField] private int _selectableIndex = 0;
    [SerializeField] private GameObject _left;
    [SerializeField] private GameObject _right;
    
    private Sequence _seq;

    private void Start()
    {
        _playerColorImage = PlayerColor.GetComponent<Image>();
        _eventSystem = EventSystem.current;
        _seq = DOTween.Sequence();
    }

    private void Update()
    {
        if (_eventSystem.currentSelectedGameObject == _right)
        {
            _seq = DOTween.Sequence();
            
            Right();
            _playerColorImage.sprite = Selectable[_selectableIndex];
            _seq.Append(_right.transform.DOScale(0.85f , 0.55f)).SetEase(Ease.OutCirc);
            _seq.Append(_right.transform.DOScale(1f, 0.5f)).SetEase(Ease.OutCirc);
        }

        else if (_eventSystem.currentSelectedGameObject == _left)
        {
            _seq = DOTween.Sequence();
            
            Left();
            _playerColorImage.sprite = Selectable[_selectableIndex];
            _seq.Append(_left.transform.DOScale(-0.85f , 0.25f)).SetEase(Ease.OutCirc);
            _seq.Append(_left.transform.DOScale(-1f, 0.5f)).SetEase(Ease.OutCirc);
        }
    }

    private void Left()
    {
        _eventSystem.SetSelectedGameObject(gameObject);
        _selectableIndex--;
        if (_selectableIndex < 0)
            _selectableIndex = Selectable.Count - 1;
        Debug.Log(Selectable[_selectableIndex]);
    }

    private void Right()
    {
        _eventSystem.SetSelectedGameObject(gameObject);
        _selectableIndex++;
        if (_selectableIndex > Selectable.Count -1)
            _selectableIndex = 0;
        Debug.Log(Selectable[_selectableIndex]);
    }
}
