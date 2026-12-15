using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Menu
{
    public class Selection : MonoBehaviour
    {
        private Sequence _seq;
        private EventSystem _eventSystem;

        [SerializeField] private GameObject _playerColor;
        private Image _playerColorImage;
        [SerializeField] private List<Sprite> _selectable = new ();
        [SerializeField] private int _selectableIndex;
        [SerializeField] private GameObject _left;
        [SerializeField] private GameObject _right;

        private void Start()
        {
            _playerColorImage = _playerColor.GetComponent<Image>();
            _eventSystem = EventSystem.current;
            _seq = DOTween.Sequence();
        }

        private void Update()
        {
            if (_eventSystem.currentSelectedGameObject == _right)
            {
                _seq = DOTween.Sequence();
            
                Right();
                _playerColorImage.sprite = _selectable[_selectableIndex];
                _seq.Append(_right.transform.DOScale(0.85f , 0.55f)).SetEase(Ease.OutCirc);
                _seq.Append(_right.transform.DOScale(1f, 0.5f)).SetEase(Ease.OutCirc);
            }

            else if (_eventSystem.currentSelectedGameObject == _left)
            {
                _seq = DOTween.Sequence();
            
                Left();
                _playerColorImage.sprite = _selectable[_selectableIndex];
                _seq.Append(_left.transform.DOScale(-0.85f , 0.25f)).SetEase(Ease.OutCirc);
                _seq.Append(_left.transform.DOScale(-1f, 0.5f)).SetEase(Ease.OutCirc);
            }
        }

        private void Left()
        {
            _eventSystem.SetSelectedGameObject(gameObject);
            _selectableIndex--;
            if (_selectableIndex < 0)
                _selectableIndex = _selectable.Count - 1;
        }

        private void Right()
        {
            _eventSystem.SetSelectedGameObject(gameObject);
            _selectableIndex++;
            if (_selectableIndex > _selectable.Count -1)
                _selectableIndex = 0;
        }
    }
}
