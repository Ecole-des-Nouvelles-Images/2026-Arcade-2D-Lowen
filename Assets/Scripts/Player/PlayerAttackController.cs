using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerAttackController : MonoBehaviour
{
    [SerializeField,Expandable] private PlayerAttackType _defaultAttackType;
    [SerializeField] private float _inputBufferTime = 0.5f;
    [SerializeField] private Transform _attackPoint;
    
    [Header("Read Only")]
    [ReadOnly] public PlayerMovementController playerMovementController;
    [SerializeField,ReadOnly,Expandable] private PlayerAttackType _currentAttackType;
    [SerializeField,ReadOnly] private Dictionary<PlayerAttackType, DamageSource> _damageSourceCulling;
    private InputBuffer _attackBuffer;

    private DamageSource _currentDamageSource;
    
    private bool _isAttacking;
    private float _timeSinceLastAttack = Mathf.Infinity;
    private float _attackUptime = Mathf.Infinity;
    
    public UnityEvent<PowerUp.PowerUp> onPowerUp;

    public void PowerUp(PowerUp.PowerUp powerUp)
    {
        onPowerUp?.Invoke(powerUp);
        Debug.Log("Powerup atk");
    }
    
    public void Awake()
    {
        _currentAttackType = _defaultAttackType;
        _attackBuffer = new InputBuffer(_inputBufferTime);
        _attackBuffer.inputCompleteEvent.AddListener(Attack);
    }

    public void Update()
    {
        if (_isAttacking)
        {
            _attackUptime += Time.deltaTime;
            if (_attackUptime > _currentAttackType.attackUptime)
            {
                FinishAttack();
            }
        }
        
        
        if(!_isAttacking)
        {
            _timeSinceLastAttack += Time.deltaTime;
            if (CanAttack() && _attackBuffer.isPressed)
            {
                _attackBuffer.TryInput();
            }
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (CanAttack())
            {
                Attack();
            }
            else
            {
                _attackBuffer.RegisterInput();
            }
        }
    }

    private void Attack()
    {
        _timeSinceLastAttack = 0;
        _attackUptime = 0;
        _isAttacking = true;
        Debug.Log($"Used attack : {_currentAttackType.name} rn");
        if (playerMovementController) playerMovementController.SwitchPlayerState(PlayerState.Attacking);
        
        
        if(_currentDamageSource)
        {
            _currentDamageSource.gameObject.SetActive(false);
            _currentDamageSource.onPowerUpHit.RemoveListener(PowerUp);
        }
        if (!_currentAttackType.isProjectile && _damageSourceCulling.TryGetValue(_currentAttackType, out DamageSource value))
        {
            _currentDamageSource = value;
        }
        else
        {
            _currentDamageSource = Instantiate(_currentAttackType.attackPrefab ,_attackPoint);
            _currentDamageSource.AddBlackListItem(gameObject);
            if(!_currentAttackType.isProjectile) _damageSourceCulling.Add(_currentAttackType,_currentDamageSource);
        }
        _currentDamageSource.gameObject.SetActive(true);
        _currentDamageSource.onPowerUpHit.AddListener(PowerUp);

    }

    private void FinishAttack()
    {
        if (playerMovementController) playerMovementController.SwitchPlayerState(PlayerState.Base);
        if(_currentDamageSource) _currentDamageSource.gameObject.SetActive(false);
        _isAttacking = false;
    }
    

    private bool CanAttack()
    {
        if (playerMovementController)
        {
            if (playerMovementController.playerState != PlayerState.Base) return false;
        }

        if (_timeSinceLastAttack < _currentAttackType.attackCooldown)
        {
            return false;
        }
        return true;
    }

    public void Reset()
    {
        FinishAttack();
    }

    public void Freeze(bool freeze)
    {
        if(freeze) FinishAttack();
    }
}