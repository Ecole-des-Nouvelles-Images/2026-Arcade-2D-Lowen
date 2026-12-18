using System;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using Random = UnityEngine.Random;

public class WindowResize : MonoBehaviour
{
    private Sequence _seq;
    [SerializeField] private AnimationCurve _animationCurve;
    [SerializeField] private float _gameDuration;
    private float _randomNumber;

    private float _maxTime;

    private bool _gameDurationActivation = true;

    [SerializeField] private float _windowMultiplier = 500;
    private float _windowNewSize;
    private RectTransform _windowRectTransform;
    [SerializeField] private float _resizeDuration;
    private Vector2 _windowStartSize;
    
    [SerializeField] private Camera _camera;
    
    [SerializeField] private RectTransform _inWindowRect;
    
    private void Start()
    {
        _randomNumber = Random.Range(0f, 1f);
        _windowRectTransform = GetComponent<RectTransform>();
        
        _windowStartSize = _windowRectTransform.sizeDelta;
    }
    
    private void Update()
    {

        
        if (_gameDurationActivation)
            _gameDuration += Time.deltaTime;

        if (!(_animationCurve.Evaluate(_gameDuration / 20) > _randomNumber)) return;
        
        //_gameDurationActivation = false;
        _seq = DOTween.Sequence();
            
        Debug.Log("cacaprout");
        Debug.Log(_gameDuration);
        _randomNumber = Random.Range(0f, 1f);
        _gameDuration = 0f;
            
        int random = (int)Random.Range(0f, 2f);

        var cameraSize = _camera.orthographicSize * 1.33f;
        var normalized = _windowRectTransform.sizeDelta/cameraSize;
            
        Debug.Log(random);
            
        _seq.Join(_windowRectTransform.DOPivot(new Vector2(random, random), 0.5f));

        _seq.Join(_windowRectTransform.DOAnchorMin(new Vector2(random, random), 0.5f));
        _seq.Join(_windowRectTransform.DOAnchorMax(new Vector2(random, random), 0.5f));
                
        //_seq.Join(_windowRectTransform.DOSizeDelta(new Vector2(random * 50, random), 0.5f));
        //if (random == 1)
           // _seq.Join(_windowRectTransform.DOMoveX(_windowRectTransform.sizeDelta.x /2, _resizeDuration).SetEase(Ease.OutCubic));
        //else
           // _seq.Join(_windowRectTransform.DOMove(_windowRectTransform.sizeDelta /2, _resizeDuration).SetEase(Ease.OutCubic));
            
        random = (int)Random.Range(0f, 2f);
        
        //_seq.Join(_inWindowRect.DOMoveX(5, _resizeDuration).SetEase(Ease.OutCubic));

        if (random == 1)

        {
            _seq.Join(_windowRectTransform
                .DOSizeDelta(
                    new Vector2(_windowRectTransform.sizeDelta.x - _windowMultiplier * normalized.x,
                        _windowRectTransform.sizeDelta.y), _resizeDuration).SetEase(Ease.OutCubic));
           // _seq.Join(_windowRectTransform.DOMoveX(-_windowRectTransform.sizeDelta.x /2, _resizeDuration).SetEase(Ease.OutCubic));
        }

        else
            _seq.Join(_windowRectTransform.DOSizeDelta
                (new Vector2(_windowRectTransform.sizeDelta.x, _windowRectTransform.sizeDelta.y  - _windowMultiplier * normalized.y / 1.75f), _resizeDuration).SetEase(Ease.OutCubic));

        _seq.Append(_windowRectTransform.DOSizeDelta(_windowStartSize, 5).SetEase(Ease.OutCubic).SetDelay(5f)); //.OnComplete(() => _gameDurationActivation = true));
    }
    [Button]
    public void FullTime()
    {
        _gameDuration = 100;
    }
}
