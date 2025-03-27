using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class respawn : MonoBehaviour
{
    // Reference to the respawn point in the scene
    public Transform respawnPoint;

    // Reference to the ForceDrop component attached to the same GameObject
    private ForceDrop forceDrop;

    // Start is called before the first frame update
    void Start()
    {
        // Initialize the ForceDrop component
        forceDrop = GetComponent<ForceDrop>();
    }

    // Update is called once per frame
    void Update()
    {
        // Check if the player has fallen below a certain threshold (y < 0)
        if (transform.position.y < 0)
        {
            // Respawn the player at the respawn point's position and rotation
            transform.position = respawnPoint.position;
            transform.rotation = respawnPoint.rotation;
        }
    }

    // Method to respawn the player at the respawn point
    public void respawnPlayer()
    {
        // Set the player's position and rotation to the respawn point's values
        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;

        // If the ForceDrop component exists, call its DropAllObjects method
        if (forceDrop != null)
        {
            forceDrop.DropAllObjects();
        }
    }
}
