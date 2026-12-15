using System;
using UnityEngine;

public class Pufferfish : ProjectileLogic
{
    [SerializeField] private float _lifeTime = 5;
    [SerializeField] private float _explosionRange = 2;
    
    [SerializeField] private LayerMask _playersLayerMask;

    private void Start()
    {
        damageSource = GetComponent<>()
    }

    private void Update()
    {
        _lifeTime -= Time.deltaTime;
        if (_lifeTime <= 0)
            Explosion();
        
        //_rb.linearVelocity = 
    }

    private void Explosion()
    {
        var aa = Physics2D.OverlapCircle(transform.position, _explosionRange, _playersLayerMask);
        if (aa != null)
        {
            Debug.Log("exploded");
        }
    }

    public override void Launch(float direction)
    {
        _rb.AddForce(new Vector2(_launchDirection.x * direction , _launchDirection.y) * _launchForce , ForceMode2D.Impulse);
    }
}
