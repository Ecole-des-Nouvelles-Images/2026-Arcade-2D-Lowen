using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

public abstract class ProjectileLogic : MonoBehaviour
{
    [Required] public DamageSource damageSource;
    public Vector2 launchDirection;
    public float launchForce;
    [Required] public Rigidbody2D rb;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        launchDirection.Normalize();
    }
    
    public abstract void Launch(PlayerMovementController player);
}
