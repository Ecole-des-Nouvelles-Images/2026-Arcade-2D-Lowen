using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UI.Menu;
using UI.Menu.Managers;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UI.WIP
{
    public class MenuManager2 : MonoBehaviour
    {
        private Sequence _seq;
        private RectTransform _rect;
        private CanvasGroup _canvasGroups;
        
        [SerializeField] private float _animationTime = 0.5f;
    
        private Button _backButton;
        private Transform _oldPanel;
        private GameObject _previousSelection;

        [SerializeField] private RectTransform _logoRect;
        [SerializeField] private List<Transform> _buttonsList;
        [SerializeField] private bool _disableBusLaunched;
        [SerializeField] private AnimationCurve _animationCurve;

        [SerializeField] private bool _fixedPanel;

        private bool _disableButtonIsLaunched;
        private bool _startedOnce;
    
        private void Start()
        {
            _rect = GetComponent<RectTransform>();  
            _canvasGroups = GameObject.Find("Canvas").GetComponent<CanvasGroup>();
            _seq = DOTween.Sequence().SetAutoKill(false).SetEase(_animationCurve);

            if (_buttonsList.Count != 0) return;
        
            foreach (Transform button in transform)
                if (button.GetComponent<Button>())
                    _buttonsList.Add(button);
        }

        private void PanelSpawning(MenuManager2 newPanel)
        {
            newPanel._seq.Join(newPanel.transform.DOScale(1, newPanel._animationTime).SetEase(Ease.OutCirc));
        }

        private void PanelDespawn()
        {
            _seq.Join(transform.DOScale(0, _animationTime).SetEase(Ease.OutCirc));
        }

        public void ChangePanel(GameObject newPanel)
        {
            var newPanelMenuManager = newPanel.GetComponent<MenuManager2>();
            
            newPanelMenuManager.PanelSpawning(newPanelMenuManager);
            if (_fixedPanel) return;
            PanelDespawn();
            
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
    }
}