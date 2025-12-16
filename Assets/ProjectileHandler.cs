using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileHandler : MonoBehaviour
{
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private SpawnPoint _spawnPoint;

    public void ResetCharacteristics()
    {
        _projectilePrefab.ResetCharacteristics();
        
        _projectilePrefab.gameObject.transform.position = _spawnPoint.transform.position;
    }
}
