using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BoxMovement : MonoBehaviour
{
    [SerializeField] private Transform endPoint;
    [SerializeField] private float moveSpeed = 1f;

    private XRGrabInteractable grabInteractable;
    private bool isMoving = true;
    
    private void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }
    
    private void Update()
    {
        if (grabInteractable.isSelected)
        {
            return;
        }

        if (!isMoving)
            return;
        
        MoveBox();
    }
    
    public void StopMovement()
    {
        isMoving = false;
    }

    public void StopMovement()
    {
        isMoving = false;
    }

    private void MoveBox()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            endPoint.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, endPoint.position) < 0.05f)
        {
            Destroy(gameObject);
        }
    }
    
    public void SetEndPoint(Transform endPoint)
    {
        this.endPoint = endPoint;
    }
}