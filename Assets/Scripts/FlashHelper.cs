using System.Collections.Generic;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

public class FlashHelper : MonoBehaviour
{ 
    [SerializeField] private Material _flashMaterial;
    [SerializeField] private List<SpriteRenderer> _spriteRenderers;
    [SerializeField] private float _defaultFlashTime;
    [SerializeField,CurveRange(0,0,1,1)] private AnimationCurve _easing;
    [Header("Test")] 
    [SerializeField] private float _testFlashTime;
    [SerializeField] private Color _testFlashColor;
    private Material _flashMaterialInstance;
    private Sequence _flashSequence;
    void Awake()
    {
        _flashMaterialInstance = new Material(_flashMaterial);
        foreach (SpriteRenderer spriteRenderer in _spriteRenderers)
            spriteRenderer.material = _flashMaterialInstance;
    }

    public void Flash(Color color, float duration)
    {
        _flashMaterialInstance.SetColor("_FlashColor", color);
        _flashMaterialInstance.SetFloat("_FlashTime", 0);
        _flashSequence?.Kill();
        _flashSequence = DOTween.Sequence();
        _flashSequence.Append(_flashMaterialInstance.DOFloat(1,"_FlashTime",duration)).SetEase(_easing);
        _flashSequence.OnComplete( () => _flashMaterialInstance.SetFloat("_FlashTime",0));
    }
    [Button]
    void TestFlash()
    {
        Flash(_testFlashColor,_testFlashTime);
    }
}
