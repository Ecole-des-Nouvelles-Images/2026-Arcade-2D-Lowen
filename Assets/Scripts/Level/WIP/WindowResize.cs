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

    [SerializeField] private float _windowMultiplier = 500;
    private float _windowNewSize;
    private RectTransform _windowRectTransform;
    [SerializeField] private float _resizeDuration;
    
    [SerializeField] private Camera _camera; 
    
    private void Start()
    {
        _randomNumber = Random.Range(0f, 1f);
        _windowRectTransform = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    private void Update()
    {
        _gameDuration += Time.deltaTime;
        
        if (_animationCurve.Evaluate(_gameDuration/20) > _randomNumber)
        {
            Debug.Log("cacaprout");
            Debug.Log(_gameDuration);
            _randomNumber = Random.Range(0f, 1f);
            _gameDuration = 0f;

            //_windowNewSize = _windowMultiplier;// * _animationCurve.Evaluate(Random.Range(0f, 1f));
            
            int random = (int)Random.Range(0f, 2f);

            var cameraSize = _camera.orthographicSize * 1.33f;
            var normalized = _windowRectTransform.sizeDelta/cameraSize;
            
            Debug.Log(random);
            
            
            //_windowRectTransform.pivot = new Vector2(random, random);

            var oldpivot = _windowRectTransform.pivot;
            
            _seq.Join(_windowRectTransform.DOPivot(new Vector2(random, random), 0));
            //_seq.Join(_windowRectTransform.DOMove(_windowRectTransform.sizeDelta, 0.5f));
            _windowRectTransform.position = _windowRectTransform.sizeDelta * random;
            
                
            random = (int)Random.Range(0f, 2f);
            
            if (random == 1)
                _seq.Join(_windowRectTransform.DOSizeDelta(new Vector2(_windowRectTransform.sizeDelta.x - (_windowMultiplier * normalized.x), _windowRectTransform.sizeDelta.y), _resizeDuration));
            
            else
                _seq.Join(_windowRectTransform.DOSizeDelta(new Vector2(_windowRectTransform.sizeDelta.x, _windowRectTransform.sizeDelta.y  - (_windowMultiplier * normalized.y) / 1.75f), _resizeDuration));
            

        }
    }
    [Button]
    public void FullTime()
    {
        _gameDuration = 100;
    }
}
