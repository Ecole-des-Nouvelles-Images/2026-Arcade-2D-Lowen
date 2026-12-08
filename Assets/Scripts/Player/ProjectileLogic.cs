using NaughtyAttributes;
using UnityEngine;

public abstract class ProjectileLogic : MonoBehaviour
{
    [Required] public DamageSource damageSource;
    
    public abstract void Launch(float direction);
}
