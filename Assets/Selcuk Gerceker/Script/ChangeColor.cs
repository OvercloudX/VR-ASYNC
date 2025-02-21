using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    // Assign the new material in the Inspector
    public Material newMaterial;

    // Assign the target GameObject in the Inspector (the one whose materials you want to change)
    public GameObject targetObject;

    public GameObject targetProps;

    // This method will be called when the script starts
    void Start()
    {
        if (targetObject != null && targetProps != null)
        {
            // Find all Renderer components in the target object and its children
            Renderer[] renderers = targetObject.GetComponentsInChildren<Renderer>();
            Renderer[] props = targetProps.GetComponentsInChildren<Renderer>();

            // Loop through each renderer and change the material
            foreach (Renderer renderer in renderers)
            {
                renderer.material = newMaterial;
            }
            foreach (Renderer prop in props)
            {
                prop.material = newMaterial;
            }

            Debug.Log("Materials changed for the target object and its children.");
        }
        else
        {
            Debug.LogWarning("No target object assigned.");
        }
    }
}


