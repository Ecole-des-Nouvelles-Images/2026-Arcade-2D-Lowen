using System;
using UnityEngine;

public class Pufferfish : ProjectileLogic
{
    [SerializeField] private float _lifeTime = 5;
    [SerializeField] private float _explosionRange = 2;
    
    [SerializeField] private LayerMask _playersLayerMask;
    
    [SerializeField] private float _pufferfishMaxSpeed = 20;

    private GameObject _player;

    [SerializeField] private float _acceleration;
    [SerializeField] private float _decceleration;

    private Vector2 _oldMoveInput;

    private void Start()
    {
        _oldMoveInput = Vector2.right;
    }

    private void Update()
    {
        _lifeTime -= Time.deltaTime;
        if (_lifeTime <= 0)
            Explosion();
        
        var aa = Physics2D.OverlapCircle(transform.position, _explosionRange, _playersLayerMask);
        if (aa != null)
        {
            Explosion();
        }
        
       // if ((_rb.linearVelocityX + _rb.linearVelocityY) /2 < _pufferfishMaxSpeed)
         //   _rb.AddForce(_player.GetComponent<PlayerMovementController>().MoveInput * _acceleration, ForceMode2D.Impulse);




        //_rb.linearVelocity = _player.GetComponent<PlayerMovementController>().MoveInput * _pufferfishSpeed;

        //_rb.linearVelocity = 
    }

    private void FixedUpdate()
    {
        
        if (_player.GetComponent<PlayerMovementController>().MoveInput != Vector2.zero)
            _oldMoveInput = _player.GetComponent<PlayerMovementController>().MoveInput;
        
        var accelerationRate = MathF.Abs(_pufferfishMaxSpeed) > 0.1 ? _acceleration : _decceleration;
        var speedDiff = _pufferfishMaxSpeed - accelerationRate;
        _rb.AddForce(_player.GetComponent<PlayerMovementController>().MoveInput * speedDiff, ForceMode2D.Impulse);
        
        if (_player.GetComponent<PlayerMovementController>().MoveInput == Vector2.zero)
            _rb.AddForce(_oldMoveInput * speedDiff, ForceMode2D.Impulse);
    }

    private void Explosion()
    {

        
        Destroy(gameObject);
    }

    public void Player(GameObject player)
    {
        _player = player;
    }

    public override void Launch(float direction)
    {
        _rb.AddForce(new Vector2(_launchDirection.x * direction , _launchDirection.y) * _launchForce , ForceMode2D.Impulse);
    }
}
