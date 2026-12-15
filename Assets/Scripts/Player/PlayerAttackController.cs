using System.Collections.Generic;
using NaughtyAttributes;
using Player.Attack;
using Unity.VisualScripting;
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

    [Header("Debug")]
    [SerializeField] private PlayerAttackType _debutType;
    
    private InputBuffer _attackBuffer;
    private InputBuffer _specialAttackBuffer;

    private DamageSource _currentDamageSource;
    
    private bool _isAttacking;
    private float _timeSinceLastAttack = Mathf.Infinity;
    private float _attackUptime = Mathf.Infinity;
    private int _currentUses = 0;
    
    public UnityEvent<PowerUp.PowerUp> onPowerUp;

    [SerializeField] private Bubble _bubblePrefab;
    private Vector2 _bubbleSpawn;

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

        _specialAttackBuffer = new InputBuffer(_inputBufferTime);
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

    public void OnSpecialAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (CanAttack())
            {
                SpecialAttack();
            }
            else
            {
               // _attackBuffer.RegisterInput();
            }
        }
    }

    private void SpecialAttack()
    {
        var bubble = Instantiate(_bubblePrefab);
        
        bubble.Launch(playerMovementController.MoveInput);
        bubble.transform.position = new Vector2(transform.position.x, transform.position.y) + new Vector2(playerMovementController.MoveInput.x * 2.5f, playerMovementController.MoveInput.y * 3) * 2;
        
    }

    private void Attack()
    {
        _timeSinceLastAttack = 0;
        _attackUptime = 0;
        _isAttacking = true;
        if (playerMovementController) playerMovementController.SwitchPlayerState(PlayerState.Attacking);

        _currentUses++;
        if(_currentUses == _currentAttackType.maxUses +1 && _currentAttackType.isLimited) ChangeAttackSet(_defaultAttackType);
        
        if(_currentDamageSource)
        {
            if(!_currentAttackType.isProjectile) _currentDamageSource.gameObject.SetActive(false);
            _currentDamageSource.onPowerUpHit.RemoveListener(PowerUp);
        }
        if (!_currentAttackType.isProjectile && _damageSourceCulling.TryGetValue(_currentAttackType, out DamageSource value))
        {
            _currentDamageSource = value;
        }
        else
        {
            if (_currentAttackType.isProjectile)
            {
                ProjectileLogic projectile = Instantiate(_currentAttackType.projectileLogic);
                projectile.transform.position = _attackPoint.position;
                projectile.Launch(playerMovementController.xMoveInputMemory);
                
                if (projectile.TryGetComponent<Pufferfish>(out Pufferfish pufferfish))
                    pufferfish.Player(gameObject);
                
                _currentDamageSource = projectile.damageSource;
            }
            else
            {
                _currentDamageSource = Instantiate(_currentAttackType.attackPrefab ,_attackPoint);
                _damageSourceCulling.Add(_currentAttackType,_currentDamageSource);
            }
            _currentDamageSource.AddBlackListItem(gameObject);
        }
        _currentDamageSource.gameObject.SetActive(true);
        _currentDamageSource.onPowerUpHit.AddListener(PowerUp);
        
        
    }

    public void ChangeAttackSet(PlayerAttackType type)
    {
        if(_currentDamageSource)
        {
            if (!_currentAttackType.isProjectile) _currentDamageSource.gameObject.SetActive(false);
            _currentDamageSource.onPowerUpHit.RemoveListener(PowerUp);
            _currentDamageSource = null;
        }
        
        _currentAttackType = type;
        _currentUses = 0;
    }

    private void FinishAttack()
    {
        if (playerMovementController) playerMovementController.SwitchPlayerState(PlayerState.Base);
        if(_currentDamageSource)
        {
            if(!_currentAttackType.isProjectile) _currentDamageSource.gameObject.SetActive(false);
        }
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

    public void OnMove(InputAction.CallbackContext context)
    {
        
    }

    public void Reset()
    {
        FinishAttack();
    }

    public void Freeze(bool freeze)
    {
        if(freeze) FinishAttack();
    }

    [Button]
    public void DebugGive()
    {
        ChangeAttackSet(_debutType);
    }
}