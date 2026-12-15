using System;
using UnityEngine;

public class PalletMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;

    private GameObject movingPallet;
    private Transform exitPoint;
    private Action onArrived;
    
    public void MovePallet(GameObject pallet, Transform destination, Action callback)
    {
        movingPallet = pallet;
        exitPoint = destination;
        onArrived = callback;
    }

    private void Update()
    {
        if (movingPallet == null || exitPoint == null)
        {
            return;
        }

        movingPallet.transform.position = Vector3.MoveTowards(
            movingPallet.transform.position,
            exitPoint.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(movingPallet.transform.position, exitPoint.position) < 0.05f)
        {
            GameObject arrivedPallet = movingPallet;

            movingPallet = null;
            exitPoint = null;

            onArrived?.Invoke();
        }
    }
}
