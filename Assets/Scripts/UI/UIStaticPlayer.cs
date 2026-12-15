using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIStaticPlayer : MonoBehaviour
{
    [SerializeField] private UIPlayerMenu _uiPrefab;
    [SerializeField] private RectTransform _prefabParent;
    [SerializeField,Scene] private string _gameplayerScene;
    [SerializeField,ReadOnly] private Dictionary<StaticPlayer,UIPlayerMenu> _playerUiLink = new();
    [SerializeField,ReadOnly] private List<UIPlayerMenu> _playerMenu = new();
     
    public void OnPlayerJoined(PlayerInput playerInput)
    {
        if (playerInput.TryGetComponent(out StaticPlayer staticPlayer))
        {
            UIPlayerMenu uiPrefab = Instantiate(_uiPrefab, _prefabParent);
            _playerUiLink.Add(staticPlayer, uiPrefab);
            _playerMenu.Add(uiPrefab);
            uiPrefab.OnReadyToggle.AddListener(OnReady);
            
            uiPrefab.OnChangeSkin.AddListener(staticPlayer.SetSkin);
            staticPlayer.SetSkin(uiPrefab.GetCurrentSkin());
            uiPrefab.OnReadyToggle.AddListener(staticPlayer.ToggleReady);
            
            staticPlayer.transform.position = new Vector3(15 * _playerUiLink.Count,0);
            staticPlayer.gameObject.name = $"StaticPlayer_{_playerUiLink.Count}";
            staticPlayer.OnCosmetiquePresetChanged.AddListener(OnCosmetiquePresetChanged);
            staticPlayer.OnThisDestroy.AddListener(OnPlayerDestroy);
            staticPlayer.PlayerInput.uiInputModule = uiPrefab.InputModule;
            
            RenderTexture renderTexture = new RenderTexture((int)uiPrefab.SelectionPreview.rectTransform.sizeDelta.x,
                (int)uiPrefab.SelectionPreview.rectTransform.sizeDelta.y, 24);
            uiPrefab.SelectionPreview.texture = renderTexture;
            staticPlayer.previewCamera.targetTexture = renderTexture;
            renderTexture.name = $"StaticPlayerRenderTexture_{_playerUiLink.Count}";
            staticPlayer.previewCamera.gameObject.SetActive(true);
        }
    }

    public void OnReady()
    {
        Debug.Log($"OnReady, everyone ready : {IsEveryPlayerReady()} at {_playerMenu.Count} players");
        if (IsEveryPlayerReady() && _playerMenu.Count >= 2)
        {
            Debug.Log("Start");
            SceneManager.LoadScene(_gameplayerScene);
        }
    }


    public bool IsEveryPlayerReady()
    {
        foreach (UIPlayerMenu playerMenu in _playerMenu)
            if (!playerMenu.isReady)
                return false;
        return true;
    }
    
    public void OnDestroy()
    {
        foreach (StaticPlayer staticPlayer in _playerUiLink.Keys)
        {
            staticPlayer.OnCosmetiquePresetChanged.RemoveListener(OnCosmetiquePresetChanged);
            staticPlayer.OnThisDestroy.RemoveListener(OnPlayerDestroy);
        }
    }

    public void OnPlayerDestroy(StaticPlayer player)
    {
        if (_playerUiLink.Remove(player))
        {
            Destroy(_playerUiLink[player].gameObject);
        };
    }

    public void OnCosmetiquePresetChanged(StaticPlayer player,CosmetiquePreset preset)
    {
        if (_playerUiLink.TryGetValue(player, out UIPlayerMenu uiPrefab))
        {
            uiPrefab.SetCosmetiquePreset(preset);
        }
    }
}
