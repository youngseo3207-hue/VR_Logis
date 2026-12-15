using UnityEngine;

public class PalletController : MonoBehaviour
{
    [SerializeField] private int maxBoxCount = 3;

    private int currentBoxCount = 0;

    public void AddBox(GameObject box)
    {
        if (currentBoxCount >= maxBoxCount)
        {
            return;
        }
        
        box.transform.SetParent(transform);
        
        Rigidbody rigidbody = box.GetComponent<Rigidbody>();

        if (rigidbody != null)
        {
            rigidbody.isKinematic = true;
            rigidbody.useGravity = false;
        }
        
        currentBoxCount++;
        
        Debug.Log("현재 적재된 박스 : " + currentBoxCount);
    }
}
