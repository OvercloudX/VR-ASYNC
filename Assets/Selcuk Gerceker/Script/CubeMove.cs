using System.Collections;
using System.Collections.Generic;
using SimpleJSON;
using System.IO;
using UnityEngine;
using System;
 
public class CubeMove : MonoBehaviour
{
    private JSONArray position = new JSONArray();
    private JSONObject jsonObject = new JSONObject();
    private Vector3 previousPosition;  // Track the previous position
    private bool hasMoved = false;     // Track if any movement has occurred
    private bool isReplaying = false;  // Track if the replay is in progress

    void Save()
    {
        string path = Application.persistentDataPath + "/" + gameObject.name + "MovementSave.json";
        Debug.Log("Saved file path: " + path);

        // Add all positions to jsonObject
        jsonObject["positions"] = position;

        // Write the updated jsonObject (with new movements) to the file
        File.WriteAllText(path, jsonObject.ToString());
    }

    void Load()
    {
        string path = Application.persistentDataPath + "/" + gameObject.name + "MovementSave.json";

        if (File.Exists(path))
        {
            string jsonString = File.ReadAllText(path);
            jsonObject = (JSONObject)JSON.Parse(jsonString);

            if (jsonObject.HasKey("positions"))
            {
                // Load previous positions and append them to the current position array
                JSONArray savedPositions = jsonObject["positions"].AsArray;

                // Start replaying the movements from the saved positions
                StartCoroutine(ReplayMovements(savedPositions));
            }
            else
            {
                Debug.Log("No 'positions' key found in saved data.");
            }
        }
        else
        {
            Debug.Log("No saved file found at " + path);
        }
    }

    IEnumerator ReplayMovements(JSONArray savedPositions)
    {
        isReplaying = true;  // Set the flag to indicate replaying is happening

        for (int i = 0; i < savedPositions.Count; i++)
        {
            JSONArray posArray = savedPositions[i].AsArray;
            Vector3 newPosition = new Vector3(posArray[0], posArray[1], posArray[2]);

            // Move the object to the saved position
            transform.position = newPosition;

            // Add a small delay to simulate playback speed (adjust this delay as needed)
            yield return new WaitForSeconds(0.01f);
        }

        isReplaying = false;  // Replay finished, we can start recording new movements now
    }

    void Start()
    {
        // Initialize the previous position to the starting position
        previousPosition = transform.position;

        // Load previous movement data
        Load();
    }

    // Update is called once per frame
    void Update()
    {
        // Only save the position if it has changed and we're not replaying
        if (!isReplaying && transform.position != previousPosition)
        {
            // Create a new JSON array for the current position
            JSONArray currentPosition = new JSONArray();
            currentPosition.Add(transform.position.x);
            currentPosition.Add(transform.position.y);
            currentPosition.Add(transform.position.z);

            // Add the current position to the existing position history
            position.Add(currentPosition);

            // Update the previous position to the current one
            previousPosition = transform.position;

            // Indicate that the object has moved
            hasMoved = true;
        }
    }

    void OnApplicationQuit()
    {
        Debug.Log("Application is quitting...");

        // Check if there has been any movement
        if (hasMoved && position.Count > 0)
        {
            Debug.Log("Saving movement data...");
            Save();  // Save only if there are movements recorded
        }
        else
        {
            Debug.Log("No movement recorded. No data will be saved.");
        }
    }
}
