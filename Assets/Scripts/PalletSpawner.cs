using System;
using UnityEngine;

public class PalletSpawner : MonoBehaviour
{
    [SerializeField] private GameObject palletPrefab;
    [SerializeField] private Transform spawnPoint;

    private GameObject currentPallet;

    private void Start()
    {
        SpawnPallet();
    }

    private void SpawnPallet()
    {
        currentPallet = Instantiate(
            palletPrefab, 
            spawnPoint.position, 
            spawnPoint.rotation
            );
    }
}
