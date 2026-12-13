using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class StaticPlayer : MonoBehaviour
{
    public static Dictionary<GameObject,StaticPlayer> Players = new();
    
    [Header("References")]
    [SerializeField] private CosmetiqueController _cosmetiqueController;
    [SerializeField] private CosmetiquePreset _defaultCosmetiquePreset;
    [SerializeField] private List<MonoBehaviour> _componentsToDisable = new List<MonoBehaviour>();
    
    [Header("SelectionScene")]
    public Camera previewCamera;
    [SerializeField] private Animator _animator;
    [SerializeField,AnimatorParam("_animator")] private string _readyParam;
    [SerializeField,AnimatorParam("_animator")] private string _defaultParam;

    public CosmetiquePreset CurrentCosmetiquePreset => _currentCosmetiquePreset;
    [SerializeField]
    private CosmetiquePreset _currentCosmetiquePreset;
    
    public UnityEvent<StaticPlayer,CosmetiquePreset> OnCosmetiquePresetChanged;
    public UnityEvent<StaticPlayer> OnThisDestroy;
    
    private PlayerInput _playerInput;
    public PlayerInput PlayerInput => _playerInput;
 
    public bool IsReady
    {
        get => _isReady;
        set => SetReady(value);
    }

    private bool _isReady = false;
    private Rigidbody2D _rigidbody2D;
    private PlayerController _playerController;
    public PlayerController PlayerController => _playerController;
    
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SetCosmetiquePreset(_defaultCosmetiquePreset);
        SetReady(false);
        Players.Add(gameObject,this);
        
        foreach(MonoBehaviour component in _componentsToDisable) component.enabled = false;
        
        _playerController = GetComponent<PlayerController>();
        _playerController.enabled = false;
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _rigidbody2D.bodyType = RigidbodyType2D.Static;
        _playerInput = GetComponent<PlayerInput>();
        _playerInput.DeactivateInput();
    }

    void OnDestroy()
    {
        Players.Remove(gameObject);
        OnThisDestroy.Invoke(this);
        _rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
        _playerController.enabled = true;
        _playerInput.ActivateInput();
        Destroy(previewCamera.gameObject);
        SceneManager.MoveGameObjectToScene(gameObject, SceneManager.GetActiveScene());
        foreach(MonoBehaviour component in _componentsToDisable) component.enabled = true;
    }

    public void SetSkin(PlayerSkin skin)
    {
        _cosmetiqueController.SetPlayerSkin(skin);
    }

    public void SetReady(bool ready)
    {
        _animator.SetBool(_readyParam, ready);
        _animator.SetBool(_defaultParam, !ready);
        _isReady = ready;
    }

    public void SetCosmetiquePreset(CosmetiquePreset preset)
    {
        _currentCosmetiquePreset = preset;
        SetSkin(preset.playerSkin);
        OnCosmetiquePresetChanged.Invoke(this, preset);
    }

    [Button]
    public void ToggleReady()
    {
        IsReady = !IsReady;
    }
    [Button]
    public void UpdateCosmetique()
    {
        SetCosmetiquePreset(_currentCosmetiquePreset);
    }
}