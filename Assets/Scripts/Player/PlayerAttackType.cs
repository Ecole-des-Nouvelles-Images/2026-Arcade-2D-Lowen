using System;
using UnityEngine;

[CreateAssetMenu(menuName = "PlayerAttackType", fileName = "new PlayerAttackType", order = 0),Serializable]
public class PlayerAttackType : ScriptableObject
{
    public float attackCooldown;
    public float attackUptime;
    
    public bool isProjectile;
    
    public DamageSource attackPrefab;
}