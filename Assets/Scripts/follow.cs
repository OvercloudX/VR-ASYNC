using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This script makes a GameObject follow another GameObject's position
public class follow : MonoBehaviour
{
    // The target GameObject to follow
    public GameObject target;

    // A flag to control whether the following behavior is active
    public bool isActive = true;

    // Update is called once per frame
    void Update()
    {
        // Check if the script is active and the target is not null
        if (isActive && target != null)
        {
            // Set the position of this GameObject to match the target's position
            transform.position = target.transform.position;
        }
    }
}
