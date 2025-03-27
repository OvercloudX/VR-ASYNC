using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class snap : MonoBehaviour
{
    public float snapRadius = 1.0f; // Radius to check for nearby objects to snap to
    public LayerMask snapLayerMask; // Layer mask to filter objects that can be snapped to

    // Start is called before the first frame update
    void Start()
    {
        // Initialization logic can be added here if needed
    }

    // Update is called once per frame
    void Update()
    {
        // Logic to be executed every frame can be added here if needed
    }

    // Call this method when the VR player picks up the object
    public void OnPickup()
    {
        // Disable collisions for this object and its children
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.enabled = false; // Disable the collider
        }
    }

    // Call this method when the VR player drops the object
    public void OnDrop()
    {
        // Rotate the object 90 degrees on the Y-axis
        transform.rotation = Quaternion.Euler(0, 90, 0);

        // Re-enable collisions for this object and its children
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.enabled = true; // Enable the collider
        }

        // Check for nearby objects within the snap radius
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, snapRadius, snapLayerMask);
        foreach (var hitCollider in hitColliders)
        {
            // Ensure the collider is valid and not the current object
            if (hitCollider != null && hitCollider.gameObject != this.gameObject)
            {
                snap otherSnap = hitCollider.GetComponent<snap>();
                if (otherSnap != null)
                {
                    // Check if this object is above the other object
                    if (transform.position.y > hitCollider.transform.position.y)
                    {
                        // Check if there is already an object snapped on top of the other object
                        Collider[] aboveColliders = Physics.OverlapSphere(
                            hitCollider.transform.position + Vector3.up * hitCollider.bounds.size.y, 
                            snapRadius, 
                            snapLayerMask
                        );

                        bool isAlreadySnapped = false;
                        foreach (var aboveCollider in aboveColliders)
                        {
                            // Ensure the collider is valid, not the current object, and above the other object
                            if (aboveCollider != null && aboveCollider.gameObject != this.gameObject && aboveCollider.transform.position.y > hitCollider.transform.position.y)
                            {
                                isAlreadySnapped = true; // An object is already snapped on top
                                break;
                            }
                        }

                        if (!isAlreadySnapped)
                        {
                            // Snap this object on top of the other object
                            Vector3 newPosition = hitCollider.transform.position;
                            newPosition.y += hitCollider.bounds.size.y; // Adjust the Y position to be on top
                            transform.position = newPosition; // Set the new position
                            break; // Exit the loop after snapping
                        }
                    }
                }
            }
        }
    }
}