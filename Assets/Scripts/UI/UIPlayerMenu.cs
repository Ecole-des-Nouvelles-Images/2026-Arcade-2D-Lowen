using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using NaughtyAttributes;
using UI.Menu;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UIPlayerMenu : MonoBehaviour
{
    public static List<UIPlayerMenu> PlayerMenus = new();
    
    [SerializeField] private Dictionary<PlayerSkin,Sprite> _spritesPerSkin;
    [SerializeField] private GameObject _defaultSelected;
    [SerializeField] private Button _readySelected;
    [SerializeField] private Selection _cosmetiqueColection;
    [SerializeField] private CanvasGroup _readyGroup; 
    [SerializeField] private RawImage _selectionPreview;
    [SerializeField] private InputSystemUIInputModule _inputModule;
    [SerializeField] private MultiplayerEventSystem _multiplayerEventSystem;
    
    public RawImage SelectionPreview => _selectionPreview;
    public InputSystemUIInputModule InputModule => _inputModule;
    
    public List<PlayerSkin> _skins = new List<PlayerSkin>();

    public int CurrentActiveIndex => _currentActiveIndex;

    [SerializeField,ReadOnly] private int _currentActiveIndex;
    
    public UnityEvent<PlayerSkin> OnChangeSkin = new();
    public UnityEvent OnReadyToggle;

    public bool isReady;

    public void Awake()
    {
        _cosmetiqueColection.OnLeft.AddListener(() => {OnSkinSwitch(-1);});
        _cosmetiqueColection.OnRight.AddListener(() => {OnSkinSwitch(1);});
        _skins = _spritesPerSkin.Keys.ToList();
        _readySelected.onClick.AddListener(ToggleReady);
        PlayerMenus.Add(this);
    }

    public void Start()
    {
        SetSkin(_skins[_currentActiveIndex]);
        OnSkinSwitch(1);
    }
    public void SetCosmetiquePreset(CosmetiquePreset cosmetiquePreset)
    {
        SetSkin(cosmetiquePreset.playerSkin);
    }

    public void SetSkin(PlayerSkin skin)
    {
        if (_spritesPerSkin.TryGetValue(skin, out Sprite sprite))
        {
            _cosmetiqueColection.SetSprite(sprite);
        }
        else
        {
            _cosmetiqueColection.SetSprite(null);
        }
    } 
    public void OnSkinSwitch(int switchIndex)
    {
        int newIndex = _currentActiveIndex;
        while(IsSkinIndexUsed(newIndex))
        {
            newIndex += switchIndex;
            if (newIndex < 0) newIndex = _spritesPerSkin.Count - 1;
            if (newIndex > _spritesPerSkin.Count - 1) newIndex = 0;
        }
        
        _currentActiveIndex = newIndex;
        
        SetSkin(_skins[_currentActiveIndex]);
        OnChangeSkin.Invoke(_skins[_currentActiveIndex]);
        Debug.Log(_currentActiveIndex);
    }

    [NaughtyAttributes.Button]
    public void ToggleReady()
    {
        OnReadyToggle.Invoke();
        isReady = !isReady;
        
        _multiplayerEventSystem.SetSelectedGameObject(isReady ? _readySelected.gameObject : _defaultSelected);
        
        _readyGroup.DOFade(isReady ? 1 : 0, 0.3f).SetEase(Ease.InOutCubic);
    }

    public bool IsSkinIndexUsed(int index)
    {
        foreach (UIPlayerMenu uiPrefab in PlayerMenus)
        {
            if (index == uiPrefab.CurrentActiveIndex) return true;
        }
        return false;
    }

    public PlayerSkin GetCurrentSkin()
    {
        return _skins[_currentActiveIndex];
    }
}
