using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnPowerUp : MonoBehaviour
{
    [SerializeField]
    private Dictionary<GameObject, float> _powerUp = new();

    private void Awake()
    {
        // _powerUp.Clear();
        // _powerUp[SwordBubblePrefab] = 60f;
    }

    public Transform PointSpawn(List<Transform> spawnPoints)
    {
        if (spawnPoints == null || spawnPoints.Count == 0) {
            return null;
        }
        int PointSpawn = Random.Range(0, spawnPoints.Count);
        return spawnPoints[PointSpawn];
    }

    public GameObject PickPowerUp()
    {
        if (_powerUp == null || _powerUp.Count == 0) {
            return null;
        }

        //Somme total des poids valides
        float totalWeight = 0f;
        foreach (KeyValuePair<GameObject, float> pair in _powerUp) {
            if (pair.Key != null && pair.Value > 0f) {
                totalWeight += pair.Value;
            }
        }
        if (totalWeight <= 0f) {
            return null;
        }

        //Tirage entre 0 et totalweight
        float randomValue = Random.Range(0f, totalWeight);
        
        //Sélection cumulative
        float cumulative = 0f;
        GameObject lastValidPrefab = null;

        foreach (KeyValuePair<GameObject, float> pair in _powerUp) {
            if (pair.Key == null || pair.Value <= 0f) {
                continue;
            }

            lastValidPrefab = pair.Key;
            cumulative += pair.Value;

            if (randomValue < cumulative)
            {
                return pair.Key;
            }
        }

        return lastValidPrefab;
    }
    
}

