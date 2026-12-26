using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerHealthController _playerHealthController;
    [SerializeField] private PlayerMovementController _playerMovementController;
    [SerializeField] private PlayerAttackController _playerAttackController;
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private FlashHelper _flashHelper;
    [SerializeField] private CosmetiqueController _cosmetiqueController;
    [SerializeField] private List<SpriteRenderer> _coloredSprites;
    [Header("Debug")]
    [SerializeField] private bool _debugMode = false;
    public UnityEvent<PlayerController> onPlayerDeath = new();
    public UnityEvent<PlayerController> onPlayerDamage = new();
    public bool isAlive = true;
    
    public PlayerHealthController PlayerHealthController => _playerHealthController;
    public PlayerMovementController PlayerMovementController => _playerMovementController;
    public PlayerAttackController PlayerAttackController => _playerAttackController;
    public CosmetiqueController CosmetiqueController => _cosmetiqueController;
    public FlashHelper FlashHelper => _flashHelper;
    
    public PlayerInput PlayerInput => _playerInput;
    

    public void Start()
    {
        _playerHealthController.onPlayerDamage.AddListener(PlayerDamage);
        _playerHealthController.onPlayerDeath.AddListener(PlayerDeath);
        
        _playerAttackController.playerMovementController = _playerMovementController;
        _playerAttackController.onPowerUp.AddListener(HandlePowerUp);
        if(!_debugMode) FreezePlayer(true);
        else ResetPlayer();
    }

    private void HandlePowerUp(PowerUp.PowerUp powerUp)
    {
        powerUp.Activate(this);
    }

    public void ResetPlayer()
    {
        isAlive = true;
        _playerHealthController.Reset();
        _playerMovementController.Reset();
        _playerAttackController.Reset();
    }

    public void RespawnPlayer(Vector3 position)
    {
        transform.position = position;
        ResetPlayer();
    }

    private void PlayerDeath()
    {
        onPlayerDeath.Invoke(this);
        isAlive = false;
        FreezePlayer(true);
    }

    private void PlayerDamage()
    {
        onPlayerDamage.Invoke(this);
    }
    
    public void FreezePlayer(bool freeze)
    {
        _playerHealthController.FreezePlayer(freeze);
        _playerMovementController.FreezePlayer(freeze);
        _playerAttackController.Freeze(freeze);
    }
    
    public void SetColor(Color color)
    {
        foreach (SpriteRenderer sprite in _coloredSprites)
        {
            sprite.color = color;
        }
    }
}