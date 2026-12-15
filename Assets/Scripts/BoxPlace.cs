using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BoxPlace : MonoBehaviour
{
    [SerializeField] private PalletController palletController;
    
    private HashSet<XRGrabInteractable> placeBoxes = new HashSet<XRGrabInteractable>();

    private void OnTriggerStay(Collider other)
    {
        XRGrabInteractable grab = other.GetComponentInParent<XRGrabInteractable>();

        if (grab == null)
        {
            return;
        }

        if (grab.isSelected)
        {
            return;
        }
        
        Rigidbody rigidbody = grab.GetComponent<Rigidbody>();

        if (rigidbody == null)
        {
            return;
        }

        if (rigidbody.linearVelocity.sqrMagnitude > 0.01f)
        {
            return;
        }

        if (rigidbody.angularVelocity.sqrMagnitude > 0.01f)
        {
            return;
        }

        if (!placeBoxes.Add(grab))
        {
            return;
        }
        
        palletController.AddBox(grab.gameObject);
    }
}
