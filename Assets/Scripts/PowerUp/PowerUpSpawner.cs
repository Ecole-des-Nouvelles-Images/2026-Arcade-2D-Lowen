using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class PowerUpSpawner : MonoBehaviour
{
    [SerializeField]
    private Dictionary<PowerUp.PowerUp, float> _powerUpWeight = new(); 
    
    private Dictionary<LevelPiece, PowerUp.PowerUp> _currentOnFieldPowerUps = new();

    public Transform GetRandomSpawnPoint(List<Transform> spawnPoints)
    {
        if (spawnPoints.Count == 0) return null;
        return spawnPoints[Random.Range(0, spawnPoints.Count)];
    }

    public PowerUp.PowerUp GetRandomPowerUp()
    {
        if (_powerUpWeight == null || _powerUpWeight.Count == 0) {
            return null;
        }

        float totalWeight = 0f;
        foreach (KeyValuePair<PowerUp.PowerUp, float> pair in _powerUpWeight) {
            if (pair.Key != null && pair.Value > 0f) {
                totalWeight += pair.Value;
            }
        }
        if (totalWeight <= 0f) {
            return null;
        }

        float weightTarget = Random.Range(0f, totalWeight);
        
        float currentWeight = 0f;
        PowerUp.PowerUp selectedPowerUp = null;

        foreach (KeyValuePair<PowerUp.PowerUp, float> pair in _powerUpWeight) {
            if (pair.Key == null || pair.Value <= 0f) {
                continue;
            }
            
            selectedPowerUp = pair.Key;
            currentWeight += pair.Value;

            if (weightTarget < currentWeight)
            {
                return pair.Key;
            }
        }
        return selectedPowerUp;
    }

    public PowerUp.PowerUp SpawnPowerUp(List<Transform> spawnPoints)
    {
        Transform target = GetRandomSpawnPoint(spawnPoints);
        PowerUp.PowerUp selectedPowerUp = GetRandomPowerUp();
        if (!target || !selectedPowerUp) return null;
        
        selectedPowerUp = Instantiate(selectedPowerUp, transform, true);
        selectedPowerUp.transform.position = target.position;
        selectedPowerUp.Reset();
        return selectedPowerUp;
    }

    public void SpawnPowerUp(LevelPiece levelPiece)
    {
        PowerUp.PowerUp selectedPowerUp = SpawnPowerUp(levelPiece.PowerUpSpawnPoints);
        if(selectedPowerUp) _currentOnFieldPowerUps.TryAdd(levelPiece,selectedPowerUp) ;
    }

    public void OnLevelPieceDispawned(LevelPiece levelPiece)
    {
        if(_currentOnFieldPowerUps.Remove(levelPiece, out PowerUp.PowerUp selectedPowerUp))
        {
            if(selectedPowerUp) Destroy(selectedPowerUp.gameObject);
        }
    }
}

