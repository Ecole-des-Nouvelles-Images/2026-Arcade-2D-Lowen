using System.Collections.Generic;
using System.Numerics;
using NaughtyAttributes;
using Unity.Cinemachine;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class FishProjectile : ProjectileLogic
{
    [SerializeField] private Vector2 _bounceDirection;
    [SerializeField] private float _bounceForce;
    [SerializeField] private float _lifeTime;
    [SerializeField] private Transform _visual;
    [SerializeField] private int _maxBounces;
    [SerializeField] private float _rayCastDistance;
    [SerializeField] private LayerMask _groundTag;
    
    private List<Vector2> _checkDirections = new List<Vector2>()
    {
        Vector2.down, Vector2.left, Vector2.right
    };
    private Dictionary<Vector2, bool> _directionCheck;
    
    
    private int _currentBounces;
    private float _currentLifeTime;

    
    
    private bool _groundBounced;
    private bool _leftBounced;
    private bool _rightBounced;

    private void Awake()
    {
        _bounceDirection.Normalize();
        _directionCheck = new Dictionary<Vector2, bool>();
        foreach (Vector2 direction in _checkDirections)
        {
            _directionCheck.Add(direction, false);
        }
    }

    void FixedUpdate()
    {
        _currentLifeTime += Time.deltaTime;
        if (_currentLifeTime >= _lifeTime) Explode();
        if (_currentBounces == _maxBounces) Explode();
        
        if(!Mathf.Approximately(rb.linearVelocity.magnitude, 0)) _visual.localEulerAngles = 
            new Vector3(_visual.localEulerAngles.x, 
                _visual.localEulerAngles.y,
                Vector2.Angle(Vector2.right, rb.linearVelocity.normalized)
                * (rb.linearVelocity.y > 0 ? 1 : -1));

        foreach (Vector2 direction in _checkDirections)
        {
            if (Physics2D.Raycast(transform.position, direction, _rayCastDistance, _groundTag))
            {
                if (!_directionCheck[direction])
                {
                    rb.linearVelocity = new Vector2(
                        direction.x != 0 ? direction.x : rb.linearVelocity.x,
                        direction.y != 0 ? direction.y : rb.linearVelocity.y
                    );
                    rb.AddForce(new Vector2(direction.x != 0 ? -direction.x : Mathf.Sign(rb.linearVelocity.x),
                        1) * _bounceDirection * _bounceForce, ForceMode2D.Impulse);
                    _currentBounces++;
                    _directionCheck[direction] = true;
                }
            }
            else _directionCheck[direction] = false;
        }
    }

    void Explode()
    {
        Destroy(gameObject);
    }
    
    public override void Launch(PlayerMovementController player)
    {
        rb.AddForce(new Vector2(launchDirection.x * player.xMoveInputMemory , launchDirection.y) * launchForce , ForceMode2D.Impulse);
    }
}
