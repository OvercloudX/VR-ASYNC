using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CannonController : MonoBehaviour
{
    private Quaternion initialRotation;
    private XRGrabInteractable grabInteractable;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        initialRotation = transform.rotation;  

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        transform.rotation = initialRotation;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        initialRotation = transform.rotation;
    }
}