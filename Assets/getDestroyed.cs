using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class getDestroyed : MonoBehaviour
{
    public bool isDestroyed = false;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            Destroy(gameObject);
            isDestroyed = true;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
}
