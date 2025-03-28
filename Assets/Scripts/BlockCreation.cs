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

    // Method to spawn the object
    public void SpawnObject()
    {
        spawnBlockPosition = gameObject.transform.position;
        spawnBlockPosition.x += 0f;
        // Instantiate the blockPrefab at the specified position and rotation
        Instantiate(blockPrefab, spawnBlockPosition, UnityEngine.Quaternion.identity, blocksParent.transform);
        
    }

    // Example usage: Spawning the object when the game starts
    void Start()
    {
        Instantiate(blockPrefab, spawnBlockPosition, UnityEngine.Quaternion.identity);
    }
}
