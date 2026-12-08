using NaughtyAttributes;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class FishProjectile : ProjectileLogic
{
    [SerializeField] private Vector2 _launchDirection;
    [SerializeField] private float _launchForce;
    
    [SerializeField] private Vector2 _bounceDirection;
    [SerializeField] private float _bounceForce;
    [SerializeField] private float _lifeTime;
    [SerializeField] private Transform _visual;
    [SerializeField] private int _maxBounces;
    [SerializeField] private float _rayCastDistance;
    [SerializeField] private LayerMask _groundTag;

    private Rigidbody2D _rb;
    private int _currentBounces;
    private float _currentLifeTime;
    private bool _groundBounced;
    private bool _leftBounced;
    private bool _rightBounced;
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _launchDirection.Normalize();
        _bounceDirection.Normalize();
    }

    void FixedUpdate()
    {
        _currentLifeTime += Time.deltaTime;
        if (_currentLifeTime >= _lifeTime) Explode();
        if (_currentBounces == _maxBounces) Explode();
        
        if(!Mathf.Approximately(_rb.linearVelocity.magnitude, 0)) _visual.localEulerAngles = 
            new Vector3(_visual.localEulerAngles.x, 
                _visual.localEulerAngles.y,Vector2.Angle(Vector2.right, _rb.linearVelocity.normalized)
                                           * (_rb.linearVelocity.y > 0 ? 1 : -1));
      

        if (Physics2D.Raycast(transform.position, Vector2.down, _rayCastDistance, _groundTag))
        {
            if(!_groundBounced)
            {
                _rb.linearVelocityY = 0;
                _rb.AddForce(new Vector2(Mathf.Sign(_rb.linearVelocity.x), 1) * _bounceDirection * _bounceForce, ForceMode2D.Impulse);
                Debug.Log($"down bounce {new Vector2(Mathf.Sign(_rb.linearVelocity.x), 1) * _bounceDirection * _bounceForce}");
                _groundBounced = true;
                _currentBounces++;
            }
        }
        else
        {
            _groundBounced = false;
        }
        
        if (Physics2D.Raycast(transform.position, Vector2.left, _rayCastDistance, _groundTag))
        {
            if(!_leftBounced)
            {
                _rb.linearVelocityX = 0;
                _rb.AddForce(new Vector2(1 , 1) * _bounceDirection * _bounceForce, ForceMode2D.Impulse);
                Debug.Log($"left bounce {new Vector2(1 , 1) * _bounceDirection * _bounceForce}");
                _leftBounced = true;
                _currentBounces++;
            }
        }
        else
        {
            _leftBounced = false;
        }
        
        if (Physics2D.Raycast(transform.position, Vector2.right, _rayCastDistance, _groundTag))
        {
            if(!_rightBounced)
            {
                _rb.linearVelocityX = 0;
                _rb.AddForce(new Vector2(-1 , 1) * _bounceDirection * _bounceForce, ForceMode2D.Impulse);
                Debug.Log($" right bounce {new Vector2(-1 , 1) * _bounceDirection * _bounceForce}");
                _rightBounced = true;
                _currentBounces++;
            }
        }
        else
        {
            _rightBounced = false;
        }

        

    }

    void Explode()
    {
        Destroy(gameObject);
    }
    
    public override void Launch(float direction)
    {
        _rb.AddForce(new Vector2(_launchDirection.x * direction , _launchDirection.y) * _launchForce , ForceMode2D.Impulse);
    }
}
