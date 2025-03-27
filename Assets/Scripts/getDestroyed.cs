using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class getDestroyed : MonoBehaviour
{
    // Flag to indicate if the object has been destroyed
    public bool isDestroyed = false;

    // Stores the initial position of the object
    private Vector3 initialPosition;

    // Stores the initial rotation of the object
    private Quaternion initialRotation;

    // Reference to the respawn point transform
    public Transform respawnPoint;

    // Flag to indicate if the object was just destroyed
    public bool justGotDestroyed = false;

    // Called when the object collides with another object
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision detected with: " + collision.gameObject.name);
        // Check if the collision is with an object tagged as "Bullet"
        if (collision.gameObject.tag == "Bullet")
        {
            // Mark the object as destroyed
            isDestroyed = true;

            // Move the object to the respawn point
            moveToSpawnPoint();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        // Save the initial position and rotation of the object
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        // Currently empty, can be used for future updates
    }

    // Moves the object to the respawn point and resets its velocity
    public void moveToSpawnPoint()
    {
        // Set the position and rotation to the respawn point's values
        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;

        // Reset the object's velocity and angular velocity
        GetComponent<Rigidbody>().velocity = Vector3.zero;
        GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
    }
}
