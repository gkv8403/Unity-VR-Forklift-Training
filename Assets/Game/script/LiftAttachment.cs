using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class LiftAttachment : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            // Ignore if it's currently grabbed
            if (other.TryGetComponent<XRGrabInteractable>(out XRGrabInteractable grab) && grab.isSelected)
                return;

            // Parent it to the lift platform
            other.transform.SetParent(transform.parent); // parent is the lift
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // If it's still parented to lift, unparent it
        if (other.transform.parent == transform.parent)
        {
            other.transform.SetParent(null);
        }
    }
}
