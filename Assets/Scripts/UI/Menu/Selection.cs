using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UI.Menu
{
    public class Selection : MonoBehaviour
    {
        [SerializeField] private GameObject _baseTarget;
        [FormerlySerializedAs("_playerColorImage")] [SerializeField] private Image _targetImage;
        [SerializeField] private GameObject _left;
        [SerializeField] private GameObject _right;
        [SerializeField] private MultiplayerEventSystem _eventSystem;

        private Sequence _seq;
    

        public UnityEvent OnLeft;
        public UnityEvent OnRight;

        private void Start()
        {
            _seq = DOTween.Sequence();
        }

        private void Update()
        {
            if (_eventSystem.currentSelectedGameObject == _right)
            {
                OnSelect(_right);
                OnRight.Invoke();
            }
            else if (_eventSystem.currentSelectedGameObject == _left)
            {
                OnSelect(_left);
                OnLeft.Invoke();
            }
        }
    
        private void OnSelect(GameObject target)
        {
            _eventSystem.SetSelectedGameObject(_baseTarget);
            _seq = DOTween.Sequence();
            _seq.Append(target.transform.DOScale(0.85f * Mathf.Sign(target.transform.localScale.x), 0.25f)).SetEase(Ease.OutCirc);
            _seq.Append(target.transform.DOScale(1f * Mathf.Sign(target.transform.localScale.x) , 0.5f)).SetEase(Ease.OutCirc);
        }

        public void SetSprite(Sprite sprite)
        {
            _targetImage.sprite = sprite;
            _targetImage.color = sprite ? Color.white : Color.magenta; 
        }
    }
}
