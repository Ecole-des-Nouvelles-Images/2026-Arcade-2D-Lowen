using System;
using DG.Tweening;
using UnityEngine;

public class Trucmaisle2 : MonoBehaviour
{
    //faut que je fasse en sorte que ça se déplace quand j'appuis sur click gauche pour suivre l'animation de trucccc
    private Sequence _seq;
    private RectTransform _rect;
    

    public void StartAnimation()
    {
        _rect = GetComponent<RectTransform>();
        
        _seq = DOTween.Sequence();
        //_seq.Join(_rect.DOAnchorMin(new Vector2(0.1f, 0), 1));
        
        //_seq.Join(_rect.DOAnchorMax(new Vector2(0.15f, 0), 1));
    }
}
