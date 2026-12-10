using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAnimations : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    public Sequence Seq;
    private RectTransform _rect;
    
    [SerializeField] private AnimationCurve _startingAnimationCurve;
    
    [SerializeField] private AnimationCurve _mouseOnAnimationCurve;
    
    [SerializeField] private bool _endAnimation = false;

    public void StartAnimation()
    {
        _rect = GetComponent<RectTransform>();
        Seq = DOTween.Sequence();
        
        Seq.Join(_rect.DOScale(1,0.5f).SetEase(_startingAnimationCurve));
    }
    
    public void EndAnimation()
    {
        _rect = GetComponent<RectTransform>();
        Seq = DOTween.Sequence();
        
        Debug.Log(gameObject.name);
        _endAnimation = true;
        Seq.Join(_rect.DOScale(0, 0.5f).SetEase(_startingAnimationCurve)).OnComplete(() => _endAnimation = false);
    }

    public void OnSelect(BaseEventData eventData)
    {   
        Debug.Log("OnSelect");
        if (!_endAnimation)
            Seq.Join(_rect.DOScale(1.15f,0.25f).SetEase(Ease.OutCirc));
    }   

    public void OnDeselect(BaseEventData eventData)
    {
        Debug.Log("OnDeselect");
        if (!_endAnimation)
            Seq.Join(_rect.DOScale(1f,0.25f).SetEase(_mouseOnAnimationCurve));
    }
}
