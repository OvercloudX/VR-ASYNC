using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;

public class CannonController : MonoBehaviour
{
    // Stores the initial rotation of the cannon
    private Quaternion initialRotation;

    // Reference to the XRGrabInteractable component for interaction
    private XRGrabInteractable grabInteractable;

    // Prefab of the bullet to be fired
    public GameObject bullet;

    // Spawn point from where the bullet will be fired
    public Transform spawnPoint;

    private void Awake()
    {
        // Get the XRGrabInteractable component attached to this GameObject
        grabInteractable = GetComponent<XRGrabInteractable>();

        // Store the initial rotation of the cannon
        initialRotation = transform.rotation;  

        // Add event listeners for grab, release, and activate actions
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
        grabInteractable.activated.AddListener(OnActivate);
    }

    // Called when the cannon is grabbed
    private void OnGrab(SelectEnterEventArgs args)
    {
        // Reset the cannon's rotation to its initial rotation
        transform.rotation = initialRotation;
    }

    // Called when the cannon is released
    private void OnRelease(SelectExitEventArgs args)
    {
        // Update the initial rotation to the current rotation
        initialRotation = transform.rotation;
    }

    // Flag to track if the cannon is in cooldown
    private bool isCooldown = false;

    // Coroutine to handle cooldown after firing
    private IEnumerator Cooldown()
    {
        isCooldown = true; // Set cooldown flag to true
        yield return new WaitForSeconds(3); // Wait for 3 seconds
        isCooldown = false; // Reset cooldown flag
    }

    // Called when the cannon is activated (e.g., trigger pressed)
    private void OnActivate(ActivateEventArgs args)
    {
        Debug.Log("Activate" + isCooldown); // Log activation and cooldown status

        // If the cannon is in cooldown, do nothing
        if (isCooldown) return;

        // Reset bullet's position and rotation to the spawn point
        bullet.transform.position = spawnPoint.position;
        bullet.transform.rotation = spawnPoint.rotation;

        // Reset bullet's velocity and angular velocity
        bullet.GetComponent<Rigidbody>().velocity = Vector3.zero;
        bullet.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;

        // Apply a forward force to the bullet to fire it
        bullet.GetComponent<Rigidbody>().AddForce(spawnPoint.forward * 1000);

        // Start the cooldown coroutine
        StartCoroutine(Cooldown());
    }
}