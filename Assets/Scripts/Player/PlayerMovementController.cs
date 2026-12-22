using System;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using Vector2 = UnityEngine.Vector2;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovementController : MonoBehaviour
{
    [Header("References"),HorizontalLine,Space(7)] 
    [SerializeField] private Transform _rotatingPart;
    
    [Header("Movement Settings"),HorizontalLine,Space(7)]
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jumpForce;
    [SerializeField,Range(0,1)] private float _groundFriction;
    [SerializeField,Range(0,1)] private float _airFriction;
    [SerializeField,Range(0,1)] private float _xKnockbackDecayMultiplier;
    [SerializeField,Range(0,1)] private float _yKnockbackDecayMultiplier;
    [SerializeField] private Vector2 _knockbackMultiplier;
    [SerializeField,Range(0,1)] private float _attackSlowingSpeed;
    [SerializeField] private float _gravityScale;
    
    [Header("Ground Check Parameter"),HorizontalLine,Space(7)]
    [SerializeField] private LayerMask _raycastGroundLayer;
    [SerializeField] private Vector2 _raycastGroundSize;
    [SerializeField] private float _raycastGroundDistance;
    
    [Header("Wall Check"),HorizontalLine,Space(7)]
    [SerializeField] private LayerMask _raycastWallLayer;
    [SerializeField] private Vector2 _raycastWallSize;
    [SerializeField] private float _raycastWallDistance;
    
    [Header("Wall Bounce"),HorizontalLine,Space(7)]
    [SerializeField] private float _wallBounceCooldown;
    [SerializeField] private float _wallBounceForce;
    [SerializeField] private Vector2 _wallBounceDirection;
    [SerializeField] private int _wallBounceFatigueAmount;
    [SerializeField] private float _bounceFatigueForce;
    [SerializeField] private float _wallSlideMaxSpeed;
    
    [Header("Dash"),HorizontalLine,Space(7)]
    [SerializeField] private float _dashForce;
    [SerializeField] private float _dashTime;
    [SerializeField] private int _dashAmount;
    [SerializeField,CurveRange(0,0,1,1,EColor.Pink)] private AnimationCurve _dashCurve;
    [SerializeField] private ParticleSystem _dashParticles;
    
    [Header("Kayote and Input Buffer"),HorizontalLine,Space(7)] 
    [SerializeField] private float _inputBufferTime;
    
    [Header("Debug"),HorizontalLine,Space(7)]
    [SerializeField] private bool _debugUpdateDebugText;
    [SerializeField] private TextMeshProUGUI _debugIsGroundedText;
    [SerializeField] private TextMeshProUGUI _debugIsInputBufferingText;
    [SerializeField] private TextMeshProUGUI _debugInBufferTimerText;
    [SerializeField] private TextMeshProUGUI _debugVelocityText;
    [SerializeField] private TextMeshProUGUI _debugPlayerStateText;
    [SerializeField] private TextMeshProUGUI _debugDashAmountText;
    [SerializeField] private TextMeshProUGUI _debugDashTimeText;
    [SerializeField] private TextMeshProUGUI _debugKnockbackText;
    [SerializeField] private TextMeshProUGUI _debugRandom;

    [ReadOnly] public bool isGrounded;
    [ReadOnly] public bool leftWallCheck;
    [ReadOnly] public bool rightWallCheck;
    [ReadOnly] public PlayerState playerState = PlayerState.Base;
    
    private Rigidbody2D _rb;
    public Rigidbody2D RB => _rb;
    private Collider2D _collider2D;
    private Vector2 _moveInput;
    public Vector2 MoveInput => _moveInput;
    public float xMoveInputMemory = 1;
    
    private Vector2 _dashDirection;
    private int _currentDashAmount;
    private int _wallBounceAmount;
    
    private float _currentStateTime;
    private float _attackCooldownTimer;
    private float _wallBounceTimer;
    
    private InputBuffer _jumpBuffer;
    private InputBuffer _dashBuffer;

    private Vector2 _currentKnockback;

    
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _collider2D = GetComponent<Collider2D>();
        
        _jumpBuffer = new InputBuffer(_inputBufferTime);
        _jumpBuffer.inputCompleteEvent.AddListener(Jump);
        
        _dashBuffer = new InputBuffer(_inputBufferTime);
        _dashBuffer.inputCompleteEvent.AddListener(Dash);
    }

    void FixedUpdate()
    {
        bool groundStateChange = isGrounded;
        isGrounded = IsGrounded();
        groundStateChange = isGrounded != groundStateChange;

        leftWallCheck = IsTouchingWall(Vector2.left);
        rightWallCheck = IsTouchingWall(Vector2.right);
        
        if (groundStateChange && isGrounded)
        {
            _currentDashAmount = _dashAmount;
            if (!_dashBuffer.TryInput()) _jumpBuffer.TryInput();
            _wallBounceAmount = 0;
        }
        
        Vector2 newVelocity = Vector2.zero;
        _rb.linearVelocityX -= _currentKnockback.x;
        float currentFriction = isGrounded ? _groundFriction : _airFriction;
        switch(playerState)
        {
            case PlayerState.Base:
                newVelocity.y = _rb.linearVelocity.y;
                float a = _rb.linearVelocity.x;
                float b = _moveSpeed * _moveInput.x;
                float c = Mathf.Abs(currentFriction * _moveSpeed * _moveInput.x);
                if(Mathf.Abs(_moveInput.x) > 0) newVelocity.x = Mathf.MoveTowards(a,b,c);
                else newVelocity.x = Mathf.MoveTowards(a,b,currentFriction * _moveSpeed / 2);

                if (!isGrounded && (rightWallCheck || leftWallCheck) && Mathf.Abs(_moveInput.x) > 0)
                    if ((rightWallCheck && _moveInput.x > 0) || (leftWallCheck && _moveInput.x < 0))
                        newVelocity.y = Mathf.Max(_wallSlideMaxSpeed, newVelocity.y);
                
                _rotatingPart.localEulerAngles = new Vector3(0 , xMoveInputMemory > 0 ? 0 : 180 ,0);
                break;
            case PlayerState.Dashing:
                newVelocity = Vector2.MoveTowards(_rb.linearVelocity ,_dashDirection * _dashForce , currentFriction * _dashForce);
                if (_currentStateTime > _dashTime)
                {
                    newVelocity.y *= 0.5f;
                    SwitchPlayerState(PlayerState.Base);
                }
                break;
            case PlayerState.Attacking:
                newVelocity.y = _rb.linearVelocity.y;
                newVelocity.x = Mathf.MoveTowards(_rb.linearVelocity.x,0 ,currentFriction * _moveSpeed * _attackSlowingSpeed);
                break;
            case PlayerState.Frozen:
                _currentKnockback = Vector2.zero;
                break;
        }
        _currentStateTime += Time.deltaTime;
        _wallBounceTimer += Time.deltaTime;
        
        newVelocity += _currentKnockback * _knockbackMultiplier;
        _currentKnockback *= new Vector2(_xKnockbackDecayMultiplier, _yKnockbackDecayMultiplier);
        _rb.linearVelocity = newVelocity;
        
        if(_debugUpdateDebugText) UpdateDebugText();
    }
    
    public void Knockback(float knockbackForce, Vector2 knockbackDirection)
    { 
        if (playerState == PlayerState.Frozen) return;
        _rb.linearVelocity = Vector2.zero;
       knockbackDirection.Normalize();
       _currentKnockback += knockbackDirection * knockbackForce;
    }
    
    public bool SwitchPlayerState (PlayerState newState, bool force = false)
    {
        
        switch (playerState)
        {
            case PlayerState.Frozen:
                if (!force) return false; 
                _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                break;
            case PlayerState.Dashing:
                _rb.gravityScale = _gravityScale;
                if(isGrounded) _currentDashAmount = _dashAmount;
                break;
        }
        switch (newState)
        {
            case PlayerState.Frozen:
                _rb.constraints = RigidbodyConstraints2D.FreezeAll;
                break;
            case PlayerState.Dashing:
                _rb.gravityScale = 0;
                _rb.linearVelocityY = 0;
                break;
            case PlayerState.Base:
                if(_dashBuffer != null)
                {
                    _dashBuffer.TryInput();
                }
                break;
        }

        playerState = newState;
        _currentStateTime = 0f;
        return true;
    }
    
    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position, _raycastGroundSize, 0, Vector2.down, _raycastGroundDistance,_raycastGroundLayer);
        return hit.collider;
    }

    public bool IsTouchingWall(Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position, 
            _raycastWallSize, 0, direction.normalized, _raycastWallDistance,_raycastWallLayer);
        return hit.collider;
    }

    private void UpdateDebugText()
    {
        if(_debugIsGroundedText) _debugIsGroundedText.text = $"Is Grounded: {IsGrounded()}";
        if(_debugIsInputBufferingText) _debugIsInputBufferingText.text = $"Is Jump Buffering: {_jumpBuffer.isPressed}";
        if(_debugInBufferTimerText) _debugInBufferTimerText.text = $"Input Jump Buffer Timer: {Time.unscaledTime - _jumpBuffer.lastPress :F}";
        if(_debugVelocityText) _debugVelocityText.text = $"Velocity: {_rb.linearVelocity.x :F} x , {_rb.linearVelocity.y :F} y";
        if(_debugPlayerStateText) _debugPlayerStateText.text = $"Player State: {playerState}";
        if(_debugDashAmountText) _debugDashAmountText.text = $"Dash Amount: {_currentDashAmount} / {_dashAmount}";
        if(_debugDashTimeText) _debugDashTimeText.text = $"Dash Time: {_currentStateTime} / {_dashTime}";
        if(_debugKnockbackText) _debugKnockbackText.text = $"Knockback: {_currentKnockback} ";
    }

    public void Jump()
    {
        _rb.linearVelocityY = 0;
        _rb.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);   
    }

    public void WallBounce()
    {
        if(!(rightWallCheck | leftWallCheck)) return;
        _wallBounceTimer = 0;
        _rb.linearVelocityY = 0;
        Vector2 direction = _wallBounceDirection * new Vector2(leftWallCheck ? 1 : -1 , 1);
        direction.Normalize();
        float force = _wallBounceForce - (_bounceFatigueForce * (_wallBounceAmount / (float)_wallBounceFatigueAmount));
        _rb.AddForce(direction * force, ForceMode2D.Impulse);
        _wallBounceAmount++;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
        if (_moveInput.x != 0)
        {
            xMoveInputMemory = _moveInput.x;
        }
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (IsGrounded() && playerState == PlayerState.Base)
            {
                Jump();
            }
            else if ((leftWallCheck | rightWallCheck) & _wallBounceTimer >= _wallBounceCooldown)
            {
                WallBounce();
            }
            else
            {
                _jumpBuffer.RegisterInput();
            }
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            if (playerState == PlayerState.Base && _currentDashAmount > 0)
            {
                Dash();
            }
            else
            {
                _dashBuffer.RegisterInput();
            }
        }
    }

    public void Dash()
    {
        if(_currentDashAmount > 0)
        {
            if (Mathf.Approximately(_moveInput.x, 0) && Mathf.Approximately(_moveInput.y, 0))
            {
                _dashDirection = Vector2.zero;
                _dashDirection.x = xMoveInputMemory;
                _dashDirection.Normalize();
            }
            else
            {
                _dashDirection = _moveInput.normalized;
            }
            
            if(_dashParticles)
            {
                float angle = Vector2.Angle(Vector2.left, _dashDirection);
                if (_dashDirection.y > 0)
                {
                    angle *= -1;
                }
                angle -= 15;
                _dashParticles.gameObject.transform.eulerAngles = new Vector3(0, 0, angle);
                _dashParticles.Play();
            }
            _currentDashAmount--;
            _wallBounceAmount = 0;
            SwitchPlayerState(PlayerState.Dashing);
        }
    }

    public void FreezePlayer(bool freeze)
    {
        SwitchPlayerState(freeze ? PlayerState.Frozen : PlayerState.Base, true);
        _collider2D.enabled = !freeze;
    }


    public void Reset()
    {
        SwitchPlayerState(PlayerState.Base);
        if(_rb)
        {
            _rb.linearVelocity = Vector2.zero;
            
            _rb.gravityScale = _gravityScale;
        }
        _currentKnockback = new Vector2(0, 0);
    }
}
public enum PlayerState
{
    Base,
    Frozen,
    Dashing,
    Attacking,
}