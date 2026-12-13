using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private Transform _backButton;

    private Sequence _seq;
    
    [SerializeField] private RectTransform _graphicsRect;
    [SerializeField] private RectTransform _audioRect;
    [SerializeField] private RectTransform _controlRect;

    [SerializeField] private Transform _selectionedTransform;
    private bool _selectionedTransformActive;
    private EventSystem _eventSystem;

    private bool _playingAnimation;

    private void Start()
    {
        _eventSystem = EventSystem.current;
    }

    public void Graphics()
    {

        _seq.Kill();
        _seq = DOTween.Sequence();
        


        _seq.Append(_audioRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));
        _seq.Append(_controlRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));
        
        _playingAnimation = true;
        
        _seq.Append(_graphicsRect.DOScaleX(1, 0.25f).SetEase(Ease.OutElastic).OnComplete(()=> _playingAnimation = false));
        

    }

    public void Audio()
    {
        _seq.Kill();
  
        _seq = DOTween.Sequence();
        


        _seq.Append(_graphicsRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));
        _seq.Append(_controlRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));   
        
        _playingAnimation = true;
        
        _seq.Append(_audioRect.DOScaleX(1, 0.25f).SetEase(Ease.OutElastic).OnComplete(()=> _playingAnimation = false));
    }

    public void Selection()
    {
        _selectionedTransformActive = true;
        _selectionedTransform.DOScaleX(1, 0.25f).SetDelay(0.25f).SetEase(Ease.OutCirc);
    }

    private void Update()
    {
        if (_selectionedTransformActive)
        {
            _selectionedTransform.position = _eventSystem.currentSelectedGameObject.transform.position;
            if (!_eventSystem.currentSelectedGameObject.GetComponent<Slider>())
            {
                _selectionedTransformActive = false;
                _selectionedTransform.DOScaleX(0, 0f).SetEase(Ease.OutCirc);
            }
        }
    }

    public void Control()
    {
            
        _seq = DOTween.Sequence();

        _seq.Append(_controlRect.DOPunchRotation(new Vector3(0, 0, 90), 0.5f, 1000));
        // _seq = DOTween.Sequence();
        // _seq.Append(_graphicsRect.DOScaleX(0, 0.25f).SetEase(Ease.OutCirc));
        // _seq.Join(_audioRect.DOScaleX(0, 0.25f).SetEase(Ease.OutCirc));
        //
        // _seq.Append(_controlRect.DOScaleX(1, 0.5f).SetEase(Ease.OutElastic));
        //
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
