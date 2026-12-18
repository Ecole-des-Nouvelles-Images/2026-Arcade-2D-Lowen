using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerUIController : MonoBehaviour
{
    private Sequence _seq;
    private RectTransform _UIRectTransform;
    private Image _UIFade;
    
    private void Start()
    {
        /*
        _UIFade = GameObject.Find("UIFade").GetComponent<Image>();
        _UIRectTransform = GameObject.Find("UILayout").GetComponent<RectTransform>();
        */
    }

    public void OnEscape(InputAction.CallbackContext context)
    {
        _seq.Join(_UIFade.DOFade(0.75f, 0.5f).SetEase(Ease.OutCubic));
        _seq.Join(_UIRectTransform.DOScale(1, 0.5f).SetEase(Ease.OutBack));
    }
}