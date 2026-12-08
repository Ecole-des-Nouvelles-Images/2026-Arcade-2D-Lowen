using System;
using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(menuName = "PlayerAttackType", fileName = "new PlayerAttackType", order = 0),Serializable]
public class PlayerAttackType : ScriptableObject
{
    public float attackCooldown;
    [HideIf("isProjectile")] public float attackUptime;
    
    public bool isProjectile;
    
    [HideIf("isProjectile")] public DamageSource attackPrefab;
    [ShowIf("isProjectile")] public ProjectileLogic projectileLogic;

    public bool isLimited;
    [ShowIf("isLimited")] public int maxUses;
    
    public Animator overrideAnimator;
}