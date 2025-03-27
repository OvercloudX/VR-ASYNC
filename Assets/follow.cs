using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class follow : MonoBehaviour
{
    public GameObject target; // The target to follow
    public bool isActive = true; // Control the activation

    // Update is called once per frame
    void Update()
    {
        if (isActive && target != null)
        {
            transform.position = target.transform.position;
        }
    }
}
