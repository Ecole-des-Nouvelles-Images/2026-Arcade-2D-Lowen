using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundSlider : MonoBehaviour
{
    [SerializeField] private List<Image> Bar;

    [SerializeField] private Sprite GreyBar;
    [SerializeField] private Sprite BlueBar;

    [SerializeField] private Image _less;
    [SerializeField] private Image _more;
    
    [SerializeField] private AudioMixer  _audioMixer;
    
    private float _oldValue;

    private int _barNumber;
    
    private Slider _slider;
    [SerializeField] private Sequence _seq;
    private float _startSizeY;

    private void Start()
    {
        _slider = GetComponent<Slider>();
        _startSizeY = Bar[0].rectTransform.sizeDelta.y;
        
        if (PlayerPrefs.HasKey(gameObject.name))
            _slider.value = PlayerPrefs.GetFloat(gameObject.name);
    }

    public void ChangeValue(int value)
    {
        var volume = _slider.value;
        _audioMixer.SetFloat(gameObject.name, volume * 18 - 80);
        PlayerPrefs.SetFloat(gameObject.name, volume);
        
        if (_slider.value > _oldValue)
        { 
            _seq.Append(_more.transform.DOScale(0.75f, 0.1f));
            _seq.Append(_more.transform.DOScale(1f, 0.1f));
        }
        else
        {
            _seq.Append(_less.transform.DOScale(0.75f, 0.1f));
            _seq.Append(_less.transform.DOScale(1f, 0.1f));
        }
            
        _oldValue = _slider.value;
        value = (int)_slider.value;
        foreach (var volumeLevel in Bar)
        {

            if (value >= _barNumber + 1)
            {
                _seq.Join(volumeLevel.rectTransform.DOSizeDelta(new Vector2(volumeLevel.rectTransform.sizeDelta.x, _startSizeY + _barNumber * 10) , 0.5f).SetEase(Ease.OutElastic));
                volumeLevel.sprite = BlueBar;
            }
            else
            {
                _seq.Join(volumeLevel.rectTransform.DOSizeDelta(new Vector2(volumeLevel.rectTransform.sizeDelta.x, _startSizeY) , 0.5f).SetEase(Ease.OutBounce));
                volumeLevel.sprite = GreyBar;
            }
                
            
            _barNumber++;
        }
        _barNumber = 0;
    }
}
