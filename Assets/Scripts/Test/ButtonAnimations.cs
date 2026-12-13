using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAnimations : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    public Sequence Seq;
    private RectTransform _rect;
    
    [SerializeField] private AnimationCurve _startingAnimationCurve;
    
    [SerializeField] private AnimationCurve _selectedAnimationCurve;
    
    [SerializeField] private bool _endAnimation = false;
    
    [SerializeField] private Vector2 Size = new Vector2(1.15f, 1.15f);
    [SerializeField] private Vector2 _oldSize;

    private void Start()
    {
        _rect = GetComponent<RectTransform>();
        _oldSize = _rect.sizeDelta;
    }

    public void StartAnimation()
    {

        Seq = DOTween.Sequence();

        Seq.Join(_rect.DOScale(1, 0.5f).SetEase(_startingAnimationCurve));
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
            if (Size.x == Size.y)
                Seq.Join(_rect.DOScale(Size,0.25f).SetEase(_selectedAnimationCurve));
            else
                Seq.Join(_rect.DOSizeDelta(_oldSize * Size, 0.25f)).SetEase(_selectedAnimationCurve);
    }   

    public void OnDeselect(BaseEventData eventData)
    {
        Debug.Log("OnDeselect");
        if (!_endAnimation)
            if (Size.x == Size.y)
                Seq.Join(_rect.DOScale(1f,0.25f).SetEase(_selectedAnimationCurve));
            else
                Seq.Join(_rect.DOSizeDelta(_oldSize, 0.25f)).SetEase(_selectedAnimationCurve);
        
    }
}
