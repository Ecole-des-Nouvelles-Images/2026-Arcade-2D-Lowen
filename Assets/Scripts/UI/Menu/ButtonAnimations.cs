using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI.Menu
{
    public class ButtonAnimations : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        private Sequence _seq;
        private RectTransform _rect;
    
        [SerializeField] private AnimationCurve _startingAnimationCurve;
        [SerializeField] private AnimationCurve _selectedAnimationCurve;
    
        [SerializeField] private bool _endAnimation;
        [SerializeField] private Vector2 _size = new(1.15f, 1.15f);
        private Vector2 _oldSize;
        private Vector2 _basePosition;
        
        [SerializeField] private bool _movingAnimation;
        [SerializeField] private float _movingStrength;
        [SerializeField] private float _movingDuration;
        [SerializeField] private AnimationCurve _movingAnimationCurve;
        
        
        private void Start()
        {
            _rect = GetComponent<RectTransform>();
            _oldSize = _rect.sizeDelta;
            _basePosition = _rect.position;
        }
        //Animation of spawning button called by MainMenuManager ButtonSpawn
        public void StartAnimation()
        {
            _seq = DOTween.Sequence();
            _seq.Join(_rect.DOScale(1, 0.5f).SetEase(_startingAnimationCurve));
        }
        //Animation of despawn button called by MainMenuManager ButtonDestroy
        public void EndAnimation()
        {
            _rect = GetComponent<RectTransform>();
            _seq = DOTween.Sequence();
        
            _endAnimation = true;
            _seq.Join(_rect.DOScale(0, 0.5f).SetEase(_startingAnimationCurve)).OnComplete(() => _endAnimation = false);
        }

        public void OnSelect(BaseEventData eventData)
        {
            if (_endAnimation) return;


            if (_size.x == _size.y)
            {
                _seq.Join(_rect.DOScale(_size,0.25f).SetEase(_selectedAnimationCurve));
                
                if (_movingAnimation)
                {
                    _seq = DOTween.Sequence();
                    _seq.Append(_rect.DOMoveY(_rect.position.y + _movingStrength, _movingDuration).SetEase(_movingAnimationCurve)).SetLoops(-1);
                }
            }



            else
                _seq.Join(_rect.DOSizeDelta(_oldSize * _size, 0.5f)).SetEase(_selectedAnimationCurve);
        }   

        public void OnDeselect(BaseEventData eventData)
        {
            _seq.Kill();
            if (_movingAnimation) _seq.Join(_rect.DOMoveY(_basePosition.y, 0.25f).SetEase(_selectedAnimationCurve));
            
            if (_endAnimation) return;
            if (_size.x == _size.y)
                _seq.Join(_rect.DOScale(1f,0.25f).SetEase(_selectedAnimationCurve));
            else
                _seq.Join(_rect.DOSizeDelta(_oldSize, 0.25f)).SetEase(_selectedAnimationCurve);
        }
    }
}
