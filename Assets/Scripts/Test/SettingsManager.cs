using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    private Sequence _seq;
    
    [SerializeField] private RectTransform _graphicsRect;
    [SerializeField] private RectTransform _audioRect;
    [SerializeField] private RectTransform _controlRect;

    [SerializeField] private Transform _selectionedTransform;
    private bool _selectionedTransformActive;
    private EventSystem _eventSystem;

    private bool _playingAnimation;
    
    [SerializeField] private List<Slider> _audioSliders = new List<Slider>();

    private void Start()
    {
        _eventSystem = EventSystem.current;
        
        _audioSliders[0].value = PlayerPrefs.GetFloat("MasterVolume");
        _audioSliders[1].value = PlayerPrefs.GetFloat("SFXVolume");
        _audioSliders[2].value = PlayerPrefs.GetFloat("MusicVolume");
        _audioSliders[3].value = PlayerPrefs.GetFloat("EnvironmentVolume");
    }
    
    private void Update()
    {
        if (_selectionedTransformActive)
        {
            _selectionedTransform.position = _eventSystem.currentSelectedGameObject.transform.position;
            if (!_eventSystem.currentSelectedGameObject.GetComponent<Slider>())
            {
                _selectionedTransform.DOKill();
                _selectionedTransformActive = false;
                _selectionedTransform.DOScaleX(0, 0f).SetEase(Ease.OutCirc);
            }
        }
    }
    
    public void Selection()
    {
        _selectionedTransformActive = true;
        _selectionedTransform.DOScaleX(1, 0.25f).SetDelay(0.25f).SetEase(Ease.OutElastic);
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
    
    public void Control()
    {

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
