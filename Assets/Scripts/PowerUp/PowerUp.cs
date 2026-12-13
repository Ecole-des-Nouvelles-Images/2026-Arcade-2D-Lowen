using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace PowerUp
{
    public abstract class PowerUp : MonoBehaviour
    {
        public UnityEvent onActivate;
        public bool isUsed;
        public void Activate(PlayerController playerController)
        {
            
            if(isUsed) return;
            isUsed = true;
            Debug.Log($"PowerUp Activated: {gameObject.name}");
            ActivatePowerUp(playerController);
        }

        public void Reset()
        {
            isUsed = false;
            ResetPowerUp();
        }
        protected abstract void ActivatePowerUp(PlayerController player);
        protected abstract void ResetPowerUp();
    }
}
