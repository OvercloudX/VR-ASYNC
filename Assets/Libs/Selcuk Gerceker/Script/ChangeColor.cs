using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    // Assign the new material in the Inspector
    public Material newMaterial;

    // This method will be called when the script starts
    void Start()
    {
        // Get all Renderer components in the children of this GameObject
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        // Loop through each renderer and change the material
        foreach (Renderer renderer in renderers)
        {
            renderer.material = newMaterial;
        }

        Debug.Log("Materials changed for the target object and its children.");
    }
}


