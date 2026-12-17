using System;
using UnityEngine;
using UnityEngine.UI;

public class CameraSize : MonoBehaviour
{
    private RawImage _rawImage;
    
    [SerializeField] private RectTransform _outlineRectTransform;
    [SerializeField] private RectTransform _parent;
    
    [SerializeField] private Vector2 _margin;

    private void Start()
    {
        _rawImage = GetComponent<RawImage>();
    }

    private void Update()
    {
        if (_outlineRectTransform.position != _rawImage.rectTransform.position)
            _outlineRectTransform.position = _rawImage.rectTransform.position;

        if (_outlineRectTransform.sizeDelta != _parent.rect.size + _margin) 
            _outlineRectTransform.sizeDelta = _parent.rect.size + _margin;
    }
}
