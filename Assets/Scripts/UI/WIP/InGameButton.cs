using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InGameButton : MonoBehaviour
{
    private EventSystem _eventSystem;
    private Sequence _seq;
    
    private TextMeshProUGUI _text;
    [SerializeField] private Image _image;
    
    private Vector2 _firstPosition;
    
    private GameObject _previousSelectedGameObject;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _eventSystem = EventSystem.current;
        _text = GetComponentInChildren<TextMeshProUGUI>();
        //_image = GetComponentInChildren<Image>();
        _firstPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!(_previousSelectedGameObject != _eventSystem.currentSelectedGameObject))
            return;
            
        if (_eventSystem.currentSelectedGameObject == gameObject)
        {
            _seq.Join(_image.DOFade(1, 0.25f).SetEase(Ease.OutCubic));
            _seq.Join(_text.DOFade(1, 0.25f).SetEase(Ease.OutCubic));
            
            _seq.Join(transform.DOScale(1.25f, 0.25f).SetEase(Ease.OutCubic));
            _seq.Join(transform.DOMoveX(transform.position.x + 15, 0.25f).SetEase(Ease.OutBack));
        }
        else
        {
            _seq.Join(_image.DOFade(0, 0.25f).SetEase(Ease.OutCubic));
            _seq.Join(_text.DOFade(0, 0.25f).SetEase(Ease.OutCubic));
            
            _seq.Join(transform.DOScale(1f, 0.25f).SetEase(Ease.OutCubic));
            _seq.Join(transform.DOMoveX(_firstPosition.x, 0.5f).SetEase(Ease.OutBack));
        }

        _previousSelectedGameObject = _eventSystem.currentSelectedGameObject;
    }
}
