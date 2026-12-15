using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UI.Menu.Managers
{
    public class MenuManager : MonoBehaviour
    {
        private Sequence _seq;
        private RectTransform _rect;
        private CanvasGroup _canvasGroups;
    
        private Button _backButton;
        private Transform _oldPanel;
        private GameObject _previousSelection;

        [SerializeField] private RectTransform _logoRect;
        [SerializeField] private List<Transform> _buttonsList;
        [SerializeField] private bool _disableBusLaunched;
        [SerializeField] private AnimationCurve _animationCurve;

        private bool _disableButtonIsLaunched;
        private bool _startedOnce;
    
        private void Start()
        {
            _rect = GetComponent<RectTransform>();  
            _canvasGroups = GameObject.Find("Canvas").GetComponent<CanvasGroup>();
            _seq = DOTween.Sequence().SetAutoKill(false).SetEase(_animationCurve);
        
            if (transform.name == "MainMenuPanel")
                _seq.Join(_rect.DOAnchorMin(new Vector2(_rect.anchorMin.x, 0.05f), 0.5f))
                    .Join(_rect.DOAnchorMax(new Vector2(0.4f, 0.975f), 0.5f))
                    .Join(_logoRect.DOAnchorMin(new Vector2(0.6f, _logoRect.anchorMin.y), 0.35f))
                    .Join(_logoRect.DOAnchorMax(new Vector2(0.8f, _logoRect.anchorMax.y), 0.35f)).SetEase(_animationCurve).Pause();

            if (_buttonsList.Count != 0) return;
        
            foreach (Transform button in transform)
                if (button.GetComponent<Button>())
                    _buttonsList.Add(button);
        }

        private void OnConfirm(InputValue value)
        {
            if (transform.name != "MainMenuPanel" || _startedOnce) return;
            StartAnimation();
            _startedOnce = true;
        }
    
        private void StartAnimation()
        {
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

        private void OnBack(InputValue value)
        {
            Debug.Log(gameObject.name);
            if (!_backButton) return;
            _backButton.onClick.Invoke();
        }

        public void BackButton(Button backButton)
        {
            _backButton = backButton;
            if (!backButton)
                _backButton = null;
        }
    
        private void ButtonDestroy()
        {
            foreach (var buttonScript in _buttonsList.Select(button => button.GetComponent<ButtonAnimations>()))
                buttonScript.EndAnimation();
        }
        //called by a button to change the panel
        public void ChangePanel(Transform newPanel)
        {
            ButtonDestroy();

            if (newPanel.name == "MainMenuPanel")
                newPanel.GetComponent<MenuManager>()._seq.PlayForward();
        
            _seq.Join(newPanel.DOScale(1,0.5f).SetEase(_animationCurve).SetDelay(0.25f).OnComplete(() => 
                { StartCoroutine(DisableButtons()); }));
        
            StartCoroutine(newPanel.GetComponent<MenuManager>().ButtonSpawn());

            if (transform.name == "MainMenuPanel")
                _seq.PlayBackwards();
            else
                _seq.Join(transform.DOScale(0, 0.5f).SetEase(Ease.OutCirc).OnComplete(() => 
                    { StartCoroutine(DisableButtons()); }));
        
            _canvasGroups.interactable = false;
        }
    
        //deactivate buttons when an animation from change panel il launched
        private IEnumerator DisableButtons()
        {
            if (_disableButtonIsLaunched) yield break;
        
            _disableButtonIsLaunched = true;
            yield return new WaitForSeconds(0.3f);
            _canvasGroups.interactable = true;
            _disableButtonIsLaunched = false;
        }
    }
}