using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnPowerUp : MonoBehaviour
{
    [SerializeField]
    private Dictionary<GameObject, float> _powerUp = new(); 
    [SerializeField] private List<Transform> _spawnPoints = new();
    private void Start()
    {
        _spawnPoints.Clear();
        /*_spawnPoints.Add(PointSpawn(_spawnPoints));
        PointSpawn(_spawnPoints);*/
        
        PickPowerUp();
    }

    public Transform PointSpawn(List<Transform> spawnPoints)
    {
        
        if (spawnPoints == null || spawnPoints.Count == 0) {
            Debug.Log("No Spawn Points");
            return null;
        }
        int PointSpawn = Random.Range(0, spawnPoints.Count);
        Debug.Log("il y a un point de spawn");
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
                Debug.Log("il y a GameObject "+totalWeight);
            }
        }
        if (totalWeight <= 0f) {
            Debug.Log("Rien");
            return null;
        }

        //Tirage entre 0 et totalweight
        float randomValue = Random.Range(0f, totalWeight);
        Debug.Log("Tirage Fait "+ randomValue);
        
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
                Debug.Log(pair.Key);
                return pair.Key;
            }
        }
        return lastValidPrefab;
    }
    
}

