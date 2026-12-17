using System;
using UnityEngine;

public class BackGroundFollow : MonoBehaviour
{
    //TEMPORAIRE EN ATTENDANT VRAI BACKGROUND POUR PARALAX
    [SerializeField] private Transform _camera;
    
    private void Update()
    {
        transform.position = (new Vector2(220, _camera.position.y));
    }
}
