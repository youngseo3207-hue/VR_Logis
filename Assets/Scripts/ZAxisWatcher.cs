using UnityEngine;

public class ZAxisWatcher  : MonoBehaviour
{
    private Vector3 lastPos;

    void Start()
    {
        lastPos = transform.position;
    }

    void LateUpdate()
    {
        if (transform.position != lastPos)
        {
            if (transform.position.z < lastPos.z)
                Debug.Log($"[Z감소] {lastPos.z:F3} -> {transform.position.z:F3}, Frame {Time.frameCount}", this);
            lastPos = transform.position;
        }
        
        Vector3 currentPosition = transform.position;

        Debug.Log(
            $"XR Origin Position: {currentPosition}"
        );
    }
}
