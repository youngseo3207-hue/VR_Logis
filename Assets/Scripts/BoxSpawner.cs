using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    [SerializeField] private GameObject boxPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform endPoint;

    [SerializeField] private float spawnInterval = 3f;

    private float _timer;

    private void Update()
    {
        _timer += Time.deltaTime;

        if (_timer >= spawnInterval)
        {
            SpawnBox();
            _timer = 0f;
        }
    }

    private void SpawnBox()
    {
        GameObject box = Instantiate(
            boxPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        BoxMovement movement = box.GetComponent<BoxMovement>();

        movement.SetEndPoint(endPoint);
    }
}