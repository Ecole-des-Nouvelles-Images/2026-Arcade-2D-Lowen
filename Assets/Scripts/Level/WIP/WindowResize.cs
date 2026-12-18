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

    private bool Activated;
    
    public void LevelStart(bool active)
    {
        _seq = DOTween.Sequence();
        
        _randomNumber = Random.Range(0f, 1f);
        _windowRectTransform = GetComponent<RectTransform>();
        
        _windowStartSize = _windowRectTransform.sizeDelta;
        
        Activated = active;
    }
    
    private void Update()
    {
        if (!Activated) return;
        
        if (_gameDurationActivation)
            _gameDuration += Time.deltaTime;

        if (!(_animationCurve.Evaluate(_gameDuration / 20) > _randomNumber)) return;
        
        //_gameDurationActivation = false;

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
            
        random = (int)Random.Range(0f, 2f);

        if (random == 1)

        {
            _seq.Join(_windowRectTransform
                .DOSizeDelta(
                    new Vector2(_windowRectTransform.sizeDelta.x - _windowMultiplier * normalized.x,
                        _windowRectTransform.sizeDelta.y), _resizeDuration).SetEase(Ease.OutCubic));
        }

        else
            _seq.Join(_windowRectTransform.DOSizeDelta
                (new Vector2(_windowRectTransform.sizeDelta.x, _windowRectTransform.sizeDelta.y  - _windowMultiplier * normalized.y / 1.75f), _resizeDuration).SetEase(Ease.OutCubic));

        _seq.Append(_windowRectTransform.DOSizeDelta(_windowStartSize, _resizeDuration).SetEase(Ease.OutCubic).SetDelay(5f)); //.OnComplete(() => _gameDurationActivation = true));
    }

    public void LevelEnd(bool active)
    {
        _seq.Kill();
        _seq.Append(_windowRectTransform.DOSizeDelta(_windowStartSize, 1).SetEase(Ease.OutCubic));
        _gameDuration = 0;
        Activated = active;
    }
    
    [Button]
    public void FullTime()
    {
        _gameDuration = 100;
    }
}
