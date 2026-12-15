using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Menu
{
    public class UiElementToSelect : MonoBehaviour
    {
        [SerializeField] private EventSystem _eventSystem;
        [SerializeField] private Selectable _elementToSelect;

        private void Start()
        {
            _eventSystem = GameObject.Find("EventSystem").GetComponent<EventSystem>();
        }

        public void JumpToElement()
        {
            _eventSystem.SetSelectedGameObject(_elementToSelect.gameObject);
        }
    }
}