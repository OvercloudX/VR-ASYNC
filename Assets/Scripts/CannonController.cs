using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;

public class CannonController : MonoBehaviour
{
    private Quaternion initialRotation;
    private XRGrabInteractable grabInteractable;
    public GameObject bullet;
    public Transform spawnPoint;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        initialRotation = transform.rotation;  

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
        grabInteractable.activated.AddListener(OnActivate);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        transform.rotation = initialRotation;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        initialRotation = transform.rotation;
    }

    private bool isCooldown = false;
    private IEnumerator Cooldown()
    {
        isCooldown = true;
        yield return new WaitForSeconds(3);
        isCooldown = false;
    }
    private void OnActivate(ActivateEventArgs args)
    {
        Debug.Log("Activate" + isCooldown);
        if (isCooldown) return;

        //bullet.GetComponent<Rigidbody>().isKinematic = false;

        bullet.transform.position = spawnPoint.position;
        bullet.transform.rotation = spawnPoint.rotation;
        bullet.GetComponent<Rigidbody>().velocity = Vector3.zero;
        bullet.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        bullet.GetComponent<Rigidbody>().AddForce(spawnPoint.forward * 1000);

        StartCoroutine(Cooldown());
    }
}