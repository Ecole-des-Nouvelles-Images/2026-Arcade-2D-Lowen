using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnPowerUp : MonoBehaviour
{
    [SerializeField]
    private Dictionary<GameObject, float> _powerUp = new();
    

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
        
    }
    
}

