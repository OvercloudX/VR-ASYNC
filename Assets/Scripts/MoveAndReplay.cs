using System.Collections;
using System.Collections.Generic;
using SimpleJSON;
using System.IO;
using UnityEngine;
using System;

public class CubeMove2 : MonoBehaviour
{
    // JSON array to store position and rotation data
    private JSONArray position = new JSONArray();
    // JSON object to store the overall data
    private JSONObject jsonObject = new JSONObject();
    // Tracks the previous position of the object
    private Vector3 previousPosition;
    // Indicates if the object has moved
    private bool hasMoved = false;
    // Indicates if replaying is in progress
    public bool isReplaying = false;
    // Indicates if recording is in progress
    private bool isRecording = false;
    // Force flag to skip replaying logic
    public bool force = false;

    // Initial position and rotation of the object
    private Vector3 initialPosition;
    private Quaternion initialRotation;

    // Timestamp to track time differences
    private double timestamp;

    // Save the recorded movement data to a JSON file
    void Save()
    {
        string path = Application.persistentDataPath + "/" + gameObject.name + "MovementSave.json";

        // Add all positions to the JSON object
        jsonObject["positions"] = position;

        // Write the JSON object to the file
        File.WriteAllText(path, jsonObject.ToString());
    }

    // Load the recorded movement data from a JSON file
    void Load()
    {
        string path = Application.persistentDataPath + "/" + gameObject.name + "MovementSave.json";

        if (File.Exists(path))
        {
            string jsonString = File.ReadAllText(path);
            jsonObject = (JSONObject)JSON.Parse(jsonString);

            if (jsonObject.HasKey("positions"))
            {
                // Load saved positions
                JSONArray savedPositions = jsonObject["positions"].AsArray;

                // Replay movements from the saved positions
                // StartCoroutine(ReplayMovements(savedPositions));
            }
        }
    }

    // Coroutine to replay movements from saved positions
    IEnumerator ReplayMovements(JSONArray savedPositions)
    {
        isReplaying = true; // Set replaying flag

        for (int i = 0; i < savedPositions.Count; i++)
        {
            // Wait for the specified time before moving to the next position
            float waitTime = savedPositions[i][6] / 1000f;
            if (waitTime > 0)
            {
                yield return new WaitForSeconds(waitTime);
            }

            if (!force)
            {
                // Extract position and rotation from the saved data
                JSONArray posArray = savedPositions[i].AsArray;
                Vector3 newPosition = new Vector3(posArray[0], posArray[1], posArray[2]);
                Quaternion newRotation = Quaternion.Euler(posArray[3], posArray[4], posArray[5]);

                // Move the object to the saved position and rotation
                transform.position = newPosition;
                transform.rotation = newRotation;

                // Reset Rigidbody velocity if present
                Rigidbody rb = GetComponent<Rigidbody>();
                if (rb != null && !rb.isKinematic)
                {
                    rb.velocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
            }
        }

        isReplaying = false; // Replay finished

        // Re-enable Rotation Constraint if present
        var rotationConstraint = GetComponent<UnityEngine.Animations.RotationConstraint>();
        if (rotationConstraint != null)
        {
            rotationConstraint.enabled = true;
        }
    }

    // Initialize the script
    void Start()
    {
        // Set the initial previous position
        previousPosition = transform.position;

        // Load previously saved movement data
        Load();
    }

    // Update is called once per frame
    void Update()
    {
        // Calculate the current timestamp
        double tm = (double)(DateTime.UtcNow - new DateTime(2024, 1, 1)).TotalMilliseconds;

        // Record position and rotation if the object has moved and recording is active
        if (!isReplaying && transform.position != previousPosition && isRecording && (tm - timestamp > 50))
        {
            // Create a JSON array for the current position and rotation
            JSONArray currentPosition = new JSONArray();
            currentPosition.Add(transform.position.x);
            currentPosition.Add(transform.position.y);
            currentPosition.Add(transform.position.z);
            currentPosition.Add(transform.rotation.eulerAngles.x);
            currentPosition.Add(transform.rotation.eulerAngles.y);
            currentPosition.Add(transform.rotation.eulerAngles.z);
            currentPosition.Add(tm - timestamp);

            // Update the timestamp
            timestamp = tm;

            // Add the current position to the position history
            position.Add(currentPosition);

            // Update the previous position
            previousPosition = transform.position;

            // Mark that the object has moved
            hasMoved = true;
        }
    }

    // Save data when the application quits
    void OnApplicationQuit()
    {

        // Save movement data if there has been any movement
        if (hasMoved && position.Count > 0)
        {
            Save();
        }
    }

    // Start recording movements
    public void StartRecording()
    {
        if (!isRecording)
        {
            isRecording = true;
            hasMoved = false;
            position.Clear();

            // Initialize the timestamp
            timestamp = (double)(DateTime.UtcNow - new DateTime(2024, 1, 1)).TotalMilliseconds;

            // Save the initial position and rotation
            initialPosition = transform.position;
            initialRotation = transform.rotation;

            // Disable Rotation Constraint if present
            var rotationConstraint = GetComponent<UnityEngine.Animations.RotationConstraint>();
            if (rotationConstraint != null)
            {
                rotationConstraint.enabled = false;
            }
        }
    }

    // Stop recording movements
    public void StopRecording()
    {
        if (isRecording)
        {
            isRecording = false;

            // Record the final position and rotation
            JSONArray currentPosition = new JSONArray();
            currentPosition.Add(transform.position.x);
            currentPosition.Add(transform.position.y);
            currentPosition.Add(transform.position.z);
            currentPosition.Add(transform.rotation.eulerAngles.x);
            currentPosition.Add(transform.rotation.eulerAngles.y);
            currentPosition.Add(transform.rotation.eulerAngles.z);
            currentPosition.Add(((double)(DateTime.UtcNow - new DateTime(2024, 1, 1)).TotalMilliseconds) - timestamp);

            // Update the timestamp
            timestamp = (double)(DateTime.UtcNow - new DateTime(2024, 1, 1)).TotalMilliseconds;

            // Add the final position to the position history
            position.Add(currentPosition);

            // Update the previous position
            previousPosition = transform.position;

            // Mark that the object has moved
            hasMoved = true;
        }
    }

    // Start replaying movements
    public void StartReplaying()
    {
        if (!isReplaying)
        {
            isReplaying = true;
            StartCoroutine(ReplayMovements(position));
        }
    }

    // Stop replaying movements
    public void StopReplaying()
    {
        if (isReplaying)
        {
            isReplaying = false;

            // Re-enable Rotation Constraint if present
            var rotationConstraint = GetComponent<UnityEngine.Animations.RotationConstraint>();
            if (rotationConstraint != null)
            {
                rotationConstraint.enabled = true;
            }
        }

        // Clear the position history
        position.Clear();
    }
}
