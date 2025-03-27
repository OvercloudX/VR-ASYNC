using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class getDestroyed : MonoBehaviour
{
    public bool isDestroyed = false;
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    public Transform respawnPoint;
    public bool justGotDestroyed = false;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            isDestroyed = true;
            moveToSpawnPoint();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void moveToSpawnPoint()
    {
        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;
        GetComponent<Rigidbody>().velocity = Vector3.zero;
        GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
    }
}
