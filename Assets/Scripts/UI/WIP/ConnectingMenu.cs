using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

public class ConnectingMenu : MonoBehaviour
{
    private Sequence _seq;
    private EventSystem _eventSystem;
    
    [SerializeField] private Image _background;
    [SerializeField] private float _fadeDuration = 0.25f;
    [SerializeField] private Button _firstButton;
    
    private bool _inputPressed;
    
    private void Update()
    {
        if (_inputPressed) return;
        InputSystem.onAnyButtonPress.CallOnce(currentAction =>
        {
            _eventSystem =  EventSystem.current;
            
            
            if (_inputPressed) return;
            _inputPressed = true;
            
            _background.DOFade(0, _fadeDuration).OnComplete(() => _eventSystem.SetSelectedGameObject(_firstButton.gameObject));
            foreach (var Child in transform.GetComponentsInChildren<Image>())
            {
                _seq = DOTween.Sequence();
                _seq.Join(Child.DOFade(0, _fadeDuration));
            }

            foreach (var Child in transform.GetComponentsInChildren<TextMeshProUGUI>())
            {
                _seq = DOTween.Sequence();
                _seq.Join(Child.DOFade(0, _fadeDuration));
            }

            Debug.Log(InputSystem.onAnyButtonPress);
        });
    }
}
