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
        _player.GetComponent<PlayerMovementController>().FreezePlayer(true);
        Debug.Log(_player.transform.GetChild(0).gameObject.name);
        _oldMoveInput.x = _player.transform.GetChild(0).rotation.y != 0 ? -1 : 1;
        _oldMoveInput.y = _player.GetComponent<PlayerMovementController>().MoveInput.y;
    }

    private void Update()
    {
        _lifeTime -= Time.deltaTime;
        if (_lifeTime <= 0)
            Explosion();
        
        var aa = Physics2D.OverlapCircle(transform.position, _explosionRange, _playersLayerMask);
        if (aa != null && aa != _player.GetComponent<Collider2D>())
        {
            Debug.Log(_player);
            Debug.Log(aa);
            Explosion();
        }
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

        _player.GetComponent<PlayerMovementController>().FreezePlayer(false);
        Debug.Log(_player.GetComponent<PlayerMovementController>().playerState);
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
