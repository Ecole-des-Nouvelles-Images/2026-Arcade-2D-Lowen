using System;
using UnityEngine;

public class Pufferfish : ProjectileLogic
{
    [SerializeField] private float _lifeTime = 5;
    [SerializeField] private float _explosionRange = 2;
    
    [SerializeField] private LayerMask _playersLayerMask;
    
    [SerializeField] private float _pufferfishMaxSpeed = 20;

    private PlayerMovementController _player;

    [SerializeField] private float _acceleration;
    [SerializeField] private float _decceleration;

    private Vector2 _oldMoveInput;
    
    private void Update()
    {
        _lifeTime -= Time.deltaTime;
        if (_lifeTime <= 0)
            Explosion();
        
        var circle = Physics2D.OverlapCircle(transform.position, _explosionRange, _playersLayerMask);
        if (circle && circle.gameObject != _player.gameObject)        
        {
            Debug.Log(_player);
            Debug.Log(circle);
            Explosion();
        }
    }

    private void FixedUpdate()
    {
        if (_player.MoveInput != Vector2.zero)
            _oldMoveInput = _player.MoveInput;
        
        var accelerationRate = MathF.Abs(_pufferfishMaxSpeed) > 0.1 ? _acceleration : _decceleration;
        var speedDiff = _pufferfishMaxSpeed - accelerationRate;
        rb.AddForce(_player.MoveInput * speedDiff, ForceMode2D.Impulse);
        
        if (_player.MoveInput == Vector2.zero)
            rb.AddForce(_oldMoveInput * speedDiff, ForceMode2D.Impulse);
    }

    private void Explosion()
    {
        _player.FreezePlayer(false);
        Debug.Log(_player.playerState);
        Destroy(gameObject);
    }

    public override void Launch(PlayerMovementController player)
    {
        _player = player;
        _player.FreezePlayer(true);
        Debug.Log(_player.transform.GetChild(0).gameObject.name);
        _oldMoveInput.x = _player.transform.GetChild(0).rotation.y != 0 ? -1 : 1;
        _oldMoveInput.y = _player.MoveInput.y;
    }
}
