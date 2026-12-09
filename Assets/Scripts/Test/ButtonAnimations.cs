using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAnimations : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Sequence _seq;
    private RectTransform _rect;
    
    [SerializeField] private AnimationCurve _startingAnimationCurve;
    
    [SerializeField] private AnimationCurve _mouseOnAnimationCurve;
    
    private bool _endAnimation = false;

    public void StartAnimation()
    {
        _rect = GetComponent<RectTransform>();
        _seq = DOTween.Sequence();
        
        _seq.Join(_rect.DOScale(1,0.5f).SetEase(_startingAnimationCurve));
    }
    
    public void EndAnimation()
    {
        _rect = GetComponent<RectTransform>();
        _seq = DOTween.Sequence();
        
        _endAnimation = true;
        _seq.Join(_rect.DOScale(0,0.5f).SetEase(_startingAnimationCurve)).OnComplete(()=>_endAnimation = false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {   
        if (!_endAnimation)
            _seq.Join(_rect.DOScale(1.15f,0.25f).SetEase(Ease.OutCirc));
    }   

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!_endAnimation)
            _seq.Join(_rect.DOScale(1f,0.25f).SetEase(_mouseOnAnimationCurve));
    }
}
