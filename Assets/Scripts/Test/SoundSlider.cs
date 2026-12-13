using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SoundSlider : MonoBehaviour
{
    [SerializeField] private List<Image> Bar;

    [SerializeField] private Sprite GreyBar;
    [SerializeField] private Sprite BlueBar;

    private int _barNumber;
    
    private Slider _slider;
    [SerializeField] private Sequence _seq;

    private void Start()
    {
        _slider = GetComponent<Slider>();
    }

    public void ChangeValue(int value)
    {
        _seq = DOTween.Sequence();
        value = (int)_slider.value;
        foreach (var volumeLevel in Bar)
        {

            if (value >= _barNumber + 1)
            {
                _seq.Join(volumeLevel.rectTransform.DOSizeDelta(new Vector2(volumeLevel.rectTransform.sizeDelta.x, 20 + _barNumber * 10) , 0.5f).SetEase(Ease.OutElastic));
                volumeLevel.sprite = BlueBar;
            }
            else
            {
                _seq.Join(volumeLevel.rectTransform.DOSizeDelta(new Vector2(volumeLevel.rectTransform.sizeDelta.x, 20) , 0.5f).SetEase(Ease.OutBounce));
                volumeLevel.sprite = GreyBar;
            }
                
            
            _barNumber++;
        }
        _barNumber = 0;
    }
}
