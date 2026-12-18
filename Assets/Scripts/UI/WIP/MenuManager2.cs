using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace UI.WIP
{
    public class MenuManager2 : MonoBehaviour
    {
        private Sequence _seq;
        private CanvasGroup _canvasGroups;
        
        [SerializeField] private RectTransform _blackRect;
        
        [SerializeField] private AnimationCurve _animationCurve;
        [SerializeField] private float _animationTime = 0.5f;
    
        public Button _backButton;

        [SerializeField] private bool _fixedPanel;
        [SerializeField] private InputSystemUIInputModule _inputModule;
    
        private void Start()
        {
            _canvasGroups = GameObject.Find("Canvas").GetComponent<CanvasGroup>();
            _seq = DOTween.Sequence();

            /*
            if (_buttonsList.Count != 0) return;
        
            foreach (Transform button in transform)
                if (button.GetComponent<Button>())
                    _buttonsList.Add(button); */
        }

        private void PanelSpawning(MenuManager2 newPanel)
        {
            _canvasGroups.interactable = false;
            newPanel._seq.Join(newPanel.transform.DOScale(1, newPanel._animationTime).SetEase(_animationCurve).OnComplete(() => _canvasGroups.interactable = true));
        }

        private void PanelDespawn()
        {
            _canvasGroups.interactable = false;
            _seq.Join(transform.DOScale(0, _animationTime/2f).SetEase(Ease.InCirc).OnComplete(() => _canvasGroups.interactable = true));
        }

        public void ChangePanel(GameObject newPanel)
        {
            var newPanelMenuManager = newPanel.GetComponent<MenuManager2>();
            newPanelMenuManager.PanelSpawning(newPanelMenuManager);
            
            if (_fixedPanel)
            {
                _seq.Join(_blackRect.GetComponent<Image>().DOFade(0.75f, _animationTime/2).SetEase(Ease.OutCubic));
                return;
            }

            _seq.Join(_blackRect.GetComponent<Image>().DOFade(0, _animationTime).SetEase(Ease.OutCubic));
            
            PanelDespawn();
        }
        
        private void Update()
        {
            if (gameObject.name != "MainMenu") return;
            if (_inputModule.cancel.action.triggered)
            {
                Debug.Log(gameObject.name);
                if (!_backButton || !_canvasGroups.interactable) return;
                _backButton.onClick.Invoke();
                //faire attention en bas 
                _backButton = null;
            }
                

        }
        
        public void BackButton(Button backButton)
        {
            _backButton = backButton;
            if (!backButton)
                _backButton = null;
        }
    }
}