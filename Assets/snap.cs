using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class snap : MonoBehaviour
{
    public float snapRadius = 1.0f; // Radius to check for nearby objects
    public LayerMask snapLayerMask; // Layer mask to filter objects to snap to

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPickup()
    {
        // Make the object ignore collisions with the player and other objects
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.enabled = false;
        }
    }

    // Call this method when the VR player drops the object
    public void OnDrop()
    {
        // rotate 90 degrees on y axis
        transform.rotation = Quaternion.Euler(0, 90, 0);
        // collisions back
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.enabled = true;
        }
        // snap to nearby objects
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, snapRadius, snapLayerMask);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider != null && hitCollider.gameObject != this.gameObject)
            {
                snap otherSnap = hitCollider.GetComponent<snap>();
                if (otherSnap != null)
                {
                    // Check if this object is above the other object
                    if (transform.position.y > hitCollider.transform.position.y)
                    {
                        // Check if there is already an object snapped on top
                        Collider[] aboveColliders = Physics.OverlapSphere(hitCollider.transform.position + Vector3.up * hitCollider.bounds.size.y, snapRadius, snapLayerMask);
                        bool isAlreadySnapped = false;
                        foreach (var aboveCollider in aboveColliders)
                        {
                            if (aboveCollider != null && aboveCollider.gameObject != this.gameObject && aboveCollider.transform.position.y > hitCollider.transform.position.y)
                            {
                                isAlreadySnapped = true;
                                break;
                            }
                        }

                        if (!isAlreadySnapped)
                        {
                            // Snap this object on top of the other object
                            Vector3 newPosition = hitCollider.transform.position;
                            newPosition.y += hitCollider.bounds.size.y; // Adjust the y position to be on top
                            transform.position = newPosition;
                            break;
                        }
                    }
                }
            }
        }
    }

    
}