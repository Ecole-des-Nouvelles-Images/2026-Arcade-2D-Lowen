using UnityEngine;

namespace PowerUp
{
    public class PowerUpDebug : PowerUp
    {
        protected override void ActivatePowerUp(PlayerController player)
        {
            Debug.Log($"Player {player.name} activated test power up");
        }

        protected override void ResetPowerUp()
        {
            
        }
    }
}