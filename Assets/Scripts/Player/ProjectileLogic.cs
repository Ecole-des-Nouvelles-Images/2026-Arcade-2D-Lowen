using NaughtyAttributes;
using UnityEngine;

public abstract class ProjectileLogic : MonoBehaviour
{
    [Required] public DamageSource damageSource;
    [Required] public Vector2 _launchDirection;
    [Required] public float _launchForce;
    
    [HideInInspector] public Rigidbody2D _rb;


    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _launchDirection.Normalize();
    }
    
    public abstract void Launch(float direction);
}
