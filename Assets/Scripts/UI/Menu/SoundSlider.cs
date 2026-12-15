using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace UI.Menu
{
    public class SoundSlider : MonoBehaviour
    {
        private Sequence _seq;
        private Slider _slider;
        [SerializeField] private AudioMixer _audioMixer;
    
        [SerializeField] private List<Image> _bar;
        private int _barNumber;
        private float _oldValue;
        private float _startSizeY;

        [SerializeField] private List<Sprite> _barColor;

        [SerializeField] private Image _less;
        [SerializeField] private Image _more;
    
        private void Start()
        {
            _slider = GetComponent<Slider>();
            _startSizeY = _bar[0].rectTransform.sizeDelta.y;
        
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
            foreach (var volumeLevel in _bar)
            {
                if (value >= _barNumber + 1)
                {
                    _seq.Join(volumeLevel.rectTransform.DOSizeDelta(new Vector2(volumeLevel.rectTransform.sizeDelta.x, _startSizeY + _barNumber * 10) , 0.5f).SetEase(Ease.OutElastic));
                    volumeLevel.sprite = _barColor[1];
                }
                else
                {
                    _seq.Join(volumeLevel.rectTransform.DOSizeDelta(new Vector2(volumeLevel.rectTransform.sizeDelta.x, _startSizeY) , 0.5f).SetEase(Ease.OutBounce));
                    volumeLevel.sprite = _barColor[0];
                }
                _barNumber++;
            }
            _barNumber = 0;
        }
    }
}
