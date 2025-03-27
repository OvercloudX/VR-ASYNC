using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class adaptiveRenderer : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.parent != null)
        {
            Renderer parentRenderer = transform.parent.GetComponent<Renderer>();
            Renderer currentRenderer = GetComponent<Renderer>();

            if (parentRenderer != null && currentRenderer != null)
            {
                currentRenderer.enabled = parentRenderer.enabled;
            }
        }
    }
}
