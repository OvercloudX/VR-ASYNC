using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class respawn : MonoBehaviour
{
    // respawn point
    public Transform respawnPoint;

    // Start is called before the first frame update
    void Start()
    {
        // start player at respawn point
        // transform.position = respawnPoint.position;
    }

    // Update is called once per frame
    void Update()
    {
        // if player falls off the map
        if (transform.position.y < 0)
        {
            // respawn player at respawn point
            transform.position = respawnPoint.position;
            transform.rotation = respawnPoint.rotation;
        }

    }

    public void respawnPlayer()
    {
        // respawn player at respawn point
        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;
    }
}
