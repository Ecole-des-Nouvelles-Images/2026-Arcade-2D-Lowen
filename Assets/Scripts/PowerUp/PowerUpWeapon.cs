using UnityEngine;

namespace PowerUp
{
    public class PowerUpWeapon : PowerUp
    {
        [SerializeField] private PlayerAttackType _weapon;
        protected override void ActivatePowerUp(PlayerController player)
        {
            if(_weapon) player.PlayerAttackController.ChangeAttackSet(_weapon);
            Destroy(gameObject);
        }

        protected override void ResetPowerUp()
        {
        }
    }
}
