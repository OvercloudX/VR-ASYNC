using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This script ensures that the renderer of the current GameObject is enabled or disabled
// based on the renderer state of its parent GameObject.
public class adaptiveRenderer : MonoBehaviour
{
    // Start is called before the first frame update
    // This method is called once when the script is initialized.
    void Start()
    {
        // No initialization logic is needed for this script.
    }

    // Update is called once per frame
    // This method is called every frame to check and update the renderer state.
    void Update()
    {
        // Check if the current GameObject has a parent.
        if (transform.parent != null)
        {
            // Get the Renderer component of the parent GameObject.
            Renderer parentRenderer = transform.parent.GetComponent<Renderer>();
            // Get the Renderer component of the current GameObject.
            Renderer currentRenderer = GetComponent<Renderer>();

            // If both the parent and current GameObjects have Renderer components,
            // synchronize the enabled state of the current GameObject's renderer
            // with the parent's renderer.
            if (parentRenderer != null && currentRenderer != null)
            {
                currentRenderer.enabled = parentRenderer.enabled;
            }
        }
    }
}
