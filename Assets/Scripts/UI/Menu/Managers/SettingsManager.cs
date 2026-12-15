using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Menu.Managers
{
    public class SettingsManager : MonoBehaviour
    {
        private Sequence _seq;
        private EventSystem _eventSystem;
    
        [SerializeField] private RectTransform _graphicsRect;
        [SerializeField] private RectTransform _audioRect;
        [SerializeField] private RectTransform _controlRect;

        [SerializeField] private Transform _selectedTransform;
        private bool _selectedActiveTransform;
    
        private bool _playingAnimation;

        private void Start()
        {
            _eventSystem = EventSystem.current;
        
        }
    
        private void Update()
        {
            if (!_selectedActiveTransform) return;
            _selectedTransform.position = _eventSystem.currentSelectedGameObject.transform.position;
        
            if (_eventSystem.currentSelectedGameObject.GetComponent<Slider>()) return;
            _selectedTransform.DOKill();
            _selectedActiveTransform = false;
            _selectedTransform.DOScaleX(0, 0f).SetEase(Ease.OutCirc);
        }
    
        public void Selection()
        {
            _selectedActiveTransform = true;
            _selectedTransform.DOScaleX(1, 0.25f).SetDelay(0.25f).SetEase(Ease.OutElastic);
        }

        //graphics button
        public void Graphics()
        {
            _seq.Kill();
            _seq = DOTween.Sequence();
        
            _seq.Append(_audioRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));
            _seq.Append(_controlRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));
        
            _playingAnimation = true;
            _seq.Append(_graphicsRect.DOScaleX(1, 0.25f).SetEase(Ease.OutElastic).OnComplete(()=> _playingAnimation = false));
        }

        //audio button
        public void Audio()
        {
            _seq.Kill();
            _seq = DOTween.Sequence();
        
            _seq.Append(_graphicsRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));
            _seq.Append(_controlRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));   
        
            _playingAnimation = true;
            _seq.Append(_audioRect.DOScaleX(1, 0.25f).SetEase(Ease.OutElastic).OnComplete(()=> _playingAnimation = false));
        }

        public void Back()
        {
            _seq.Kill();
            _seq = DOTween.Sequence();
        
            _seq.Append(_graphicsRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));
            _seq.Append(_audioRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));
            _seq.Append(_controlRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));   

        }

        public void Fullscreen()
        {
            Screen.fullScreen = !Screen.fullScreen;
        }

        public void Leave()
        {
            Application.Quit();
        }
    }
}
