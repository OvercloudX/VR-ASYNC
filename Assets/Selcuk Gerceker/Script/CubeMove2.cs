using System.Collections;
using System.Collections.Generic;
using SimpleJSON;
using System.IO;
using UnityEngine;
using System;
 
public class CubeMove2 : MonoBehaviour
{
    private JSONArray position = new JSONArray();
    private JSONObject jsonObject = new JSONObject();
    private Vector3 previousPosition;  // Track the previous position
    private bool hasMoved = false;     // Track if any movement has occurred
    public bool isReplaying = false;  // Track if the replay is in progress
    private bool isRecording = false;   // Track if the recording is in progress

    private double timestamp;

    void Save()
    {
        string path = Application.persistentDataPath + "/" + gameObject.name + "MovementSave.json";
        Debug.Log("[CubeMove2] Saved file path: " + path);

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
                //StartCoroutine(ReplayMovements(savedPositions));
            }
            else
            {
                Debug.Log("[CubeMove2] No 'positions' key found in saved data.");
            }
        }
        else
        {
            Debug.Log("[CubeMove2] No saved file found at " + path);
        }
    }

    IEnumerator ReplayMovements(JSONArray savedPositions)
    {
        isReplaying = true;  // Set the flag to indicate replaying is happening

        Debug.Log("[CubeMove2] ReplayMovements started..." + savedPositions.Count);

        for (int i = 0; i < savedPositions.Count; i++)
        {
            float waitTime = savedPositions[i][6] / 1000f;

            if (waitTime > 0)
            {
                yield return new WaitForSeconds(waitTime);
            }

            JSONArray posArray = savedPositions[i].AsArray;
            Vector3 newPosition = new Vector3(posArray[0], posArray[1], posArray[2]);
            Quaternion newRotation = Quaternion.Euler(posArray[3], posArray[4], posArray[5]);

            // Move the object to the saved position
            transform.position = newPosition;
            transform.rotation = newRotation;
            // set velocity to 0
            GetComponent<Rigidbody>().velocity = Vector3.zero;
            GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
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
        if (!isReplaying && transform.position != previousPosition && isRecording)
        {
            // Create a new JSON array for the current position
            JSONArray currentPosition = new JSONArray();
            // Add the current position to the array
            currentPosition.Add(transform.position.x);
            currentPosition.Add(transform.position.y);
            currentPosition.Add(transform.position.z);
            // add the rotation
            currentPosition.Add(transform.rotation.eulerAngles.x);
            currentPosition.Add(transform.rotation.eulerAngles.y);
            currentPosition.Add(transform.rotation.eulerAngles.z);
            // Add the time difference between the current and previous position
            currentPosition.Add(((double)(DateTime.UtcNow - new DateTime(2024, 1, 1)).TotalMilliseconds) - timestamp);

            timestamp = (double)(DateTime.UtcNow - new DateTime(2024, 1, 1)).TotalMilliseconds;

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
        Debug.Log("[CubeMove2] Application is quitting...");

        // Check if there has been any movement
        if (hasMoved && position.Count > 0)
        {
            Debug.Log("[CubeMove2] Saving movement data...");
            Save();  // Save only if there are movements recorded
        }
        else
        {
            Debug.Log("[CubeMove2] No movement recorded. No data will be saved.");
        }
    }


    public void StartRecording()
    {
        if (!isRecording)
        {
            isRecording = true;
            hasMoved = false;
            position.Clear();
            // time in ms
            timestamp = (double)(DateTime.UtcNow - new DateTime(2024, 1, 1)).TotalMilliseconds;
            Debug.Log("[CubeMove2] Recording started...");
        }
        else
        {
            Debug.Log("[CubeMove2] Recording is already in progress...");
        }
    }

    public void StopRecording()
    {
        if (isRecording)
        {
            isRecording = false;
            Debug.Log("[CubeMove2] Recording stopped.");

            // Create a new JSON array for the current position
            JSONArray currentPosition = new JSONArray();
            // Add the current position to the array
            currentPosition.Add(transform.position.x);
            currentPosition.Add(transform.position.y);
            currentPosition.Add(transform.position.z);
            // add the rotation
            currentPosition.Add(transform.rotation.eulerAngles.x);
            currentPosition.Add(transform.rotation.eulerAngles.y);
            currentPosition.Add(transform.rotation.eulerAngles.z);
            // Add the time difference between the current and previous position
            currentPosition.Add(((double)(DateTime.UtcNow - new DateTime(2024, 1, 1)).TotalMilliseconds) - timestamp);

            timestamp = (double)(DateTime.UtcNow - new DateTime(2024, 1, 1)).TotalMilliseconds;

            // Add the current position to the existing position history
            position.Add(currentPosition);

            // Update the previous position to the current one
            previousPosition = transform.position;

            // Indicate that the object has moved
            hasMoved = true;
        }
        else
        {
            Debug.Log("[CubeMove2] No recording in progress...");
        }
    }

    public void StartReplaying()
    {
        if (!isReplaying)
        {
            isReplaying = true;
            StartCoroutine(ReplayMovements(position));
            Debug.Log("[CubeMove2] Replaying movements...");
        }
        else
        {
            Debug.Log("[CubeMove2] Replay is already in progress...");
        }
    }

    public void StopReplaying()
    {
        if (isReplaying)
        {
            isReplaying = false;
            Debug.Log("[CubeMove2] Replay stopped.");
        }
        else
        {
            Debug.Log("[CubeMove2] No replay in progress...");
        }

        position.Clear();
    }
}
