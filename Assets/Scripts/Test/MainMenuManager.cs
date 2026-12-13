using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    private Sequence _seq;
    private RectTransform _rect;
    [SerializeField] private EventSystem _eventSystem;
    
    [SerializeField] private AnimationCurve _animationCurve;
    
    private RectTransform _logoRectTransform;
    [SerializeField] private Transform _logoTransform;
    [SerializeField] private Transform _settingsPanel;
    
    [SerializeField] private List<Transform> _buttonsList;

    private GameObject _previousSelection;
    
    private bool _startedOnce;

    private void Update()
    {

        
        Debug.Log(_eventSystem.currentSelectedGameObject.name);
    }

    private void Start()
    {
        _rect = GetComponent<RectTransform>();
        _logoRectTransform = _logoTransform.GetComponent<RectTransform>();
        
        _seq = DOTween.Sequence().SetAutoKill(false).SetEase(_animationCurve);

        foreach (Transform button in transform)
        {
            _buttonsList.Add(button);
        }

        _seq.Join(_rect.DOAnchorMin(new Vector2(_rect.anchorMin.x, 0.05f), 0.5f))
            .Join(_rect.DOAnchorMax(new Vector2(0.4f, 0.975f), 0.5f))
            .Join(_logoRectTransform.DOAnchorMin(new Vector2(0.6f, _logoRectTransform.anchorMin.y), 0.35f))
            .Join(_logoRectTransform.DOAnchorMax(new Vector2(0.8f, _logoRectTransform.anchorMax.y), 0.35f)).SetEase(_animationCurve).Pause();
    }

    private void OnConfirm(InputValue value)
    {
        if (_startedOnce) return;
        StartAnimation();
        _startedOnce = true;
    }

    public void StartAnimation()
    {
        //_seq = DOTween.Sequence().SetAutoKill(false).SetEase(_animationCurve);
        _seq.Play().SetEase(_animationCurve).OnComplete(() => StartCoroutine(ButtonSpawn()));
        _seq.PlayForward();
    }

    private IEnumerator ButtonSpawn()
    {
        foreach (var button in _buttonsList)
        {
            button.gameObject.SetActive(true);
            
            var buttonScript = button.GetComponent<ButtonAnimations>();
            buttonScript.StartAnimation();
            yield return new WaitForSeconds(0.25f);
        }
    }

    private void ButtonDestroy()
    {
        foreach (var button in _buttonsList)
        {       
            var buttonScript = button.GetComponent<ButtonAnimations>();
            buttonScript.Seq.Kill();
            buttonScript.EndAnimation();
        }
    }

    public void Settings()
    {
        _seq.Kill();
        ButtonDestroy();
        
        _seq.PlayBackwards();
        _seq.Join(_settingsPanel.DOScale(1,0.5f).SetEase(_animationCurve).SetDelay(0.25f));
    }
}