using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UIElements;


public class BlockCreation : MonoBehaviour
{
    // Reference to the blockPrefab
    public GameObject blockPrefab;
    public GameObject blocksParent;

    private UnityEngine.Vector3 spawnBlockPosition;
    private bool allowCreation;

    // Method to spawn the object
    public void SpawnObject()
    {
        Debug.Log("test create");
        if(allowCreation) {
            Debug.Log("create");
            spawnBlockPosition = gameObject.transform.position;
            spawnBlockPosition.x += 0f;
            // Instantiate the blockPrefab at the specified position and rotation
            Instantiate(blockPrefab, spawnBlockPosition, UnityEngine.Quaternion.identity, blocksParent.transform);
            allowCreation = false;
            Debug.Log("can't create");
            StartCoroutine(ResetAllowCreation());
        }
    }

    // Example usage: Spawning the object when the game starts
    void Start()
    {
        allowCreation = true;
    }

    private IEnumerator ResetAllowCreation()
    {
        yield return new WaitForSeconds(10f);
        allowCreation = true;
        Debug.Log("can create");
    }
}
