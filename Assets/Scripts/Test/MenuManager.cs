using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    private Sequence _seq;
    private RectTransform _rect;
    private EventSystem _eventSystem;
    
    [SerializeField] private AnimationCurve _animationCurve;
    
    [SerializeField] private RectTransform _logoRect;
    [SerializeField] private Transform _newPanel;
    
    [SerializeField] private List<Transform> _buttonsList;

    private GameObject _previousSelection;
    
    [SerializeField] private bool _isMainMenu;
    [SerializeField] private bool _isNewPanelMainMenu;

    private CanvasGroup _canvasGroups;
    [SerializeField] private bool _isLaunched;
    
    private bool _startedOnce;
    [SerializeField] private float _nextSceneActivateButtonCooldown = 0.3f;

    private void Update()
    {
        Debug.Log(_eventSystem.currentSelectedGameObject.name);
    }

    private void Start()
    {
        _canvasGroups = GameObject.Find("Canvas").GetComponent<CanvasGroup>();
        _eventSystem = EventSystem.current;
        _rect = GetComponent<RectTransform>();  
        _seq = DOTween.Sequence().SetAutoKill(false).SetEase(_animationCurve);


        if (_isMainMenu)
            _seq.Join(_rect.DOAnchorMin(new Vector2(_rect.anchorMin.x, 0.05f), 0.5f))
                .Join(_rect.DOAnchorMax(new Vector2(0.4f, 0.975f), 0.5f))
                .Join(_logoRect.DOAnchorMin(new Vector2(0.6f, _logoRect.anchorMin.y), 0.35f))
                .Join(_logoRect.DOAnchorMax(new Vector2(0.8f, _logoRect.anchorMax.y), 0.35f)).SetEase(_animationCurve).Pause();
        
        if (_buttonsList.Count == 0)
            foreach (Transform button in transform)
            {
                if (button.GetComponent<Button>())
                {
                    _buttonsList.Add(button);
                }   
            }
    }

    private void OnConfirm(InputValue value)
    {
        if (!_isMainMenu || _startedOnce) return;
        StartAnimation();
        _startedOnce = true;
    }

    private void StartAnimation()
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
                yield return new WaitForSeconds(0.1f);
        }
    }

    private void ButtonDestroy()
    {
        foreach (var button in _buttonsList)
        {
            var buttonScript = button.GetComponent<ButtonAnimations>();
            buttonScript.EndAnimation();
        }
    }

    public void ChangePanel(Transform newPanel)
    {

        
        ButtonDestroy();
        
        if(_isNewPanelMainMenu)
            newPanel.GetComponent<MenuManager>()._seq.PlayForward();
        _seq.Join(newPanel.DOScale(1,0.5f).SetEase(_animationCurve).SetDelay(0.25f).OnComplete(() =>
        {
                StartCoroutine(test());
        }));
        
        StartCoroutine(newPanel.GetComponent<MenuManager>().ButtonSpawn());

        if (_isMainMenu)
            _seq.PlayBackwards();
        else
        {
            _seq.Join(transform.DOScale(0, 0.5f).SetEase(Ease.OutCirc).OnComplete(() =>
            {
                    StartCoroutine(test());
            }));
        }
        _canvasGroups.interactable = false;
    }

    private IEnumerator test()
    {
        
        if (_isLaunched == false)
        {
            _isLaunched = true;
            yield return new WaitForSeconds(0.3f);
            _canvasGroups.interactable = true;
            _isLaunched = false;
        }

    }
}