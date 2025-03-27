using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

// This script forces the player to drop all objects they are holding in VR.
public class ForceDrop : MonoBehaviour
{
    // Reference to the left hand interactor.
    public XRBaseInteractor leftHand;

    // Reference to the right hand interactor.
    public XRBaseInteractor rightHand;

    // Method to forcefully drop all objects held by both hands.
    public void DropAllObjects()
    {
        // Check if the left hand is holding an object.
        if (leftHand.hasSelection)
        {
            // Force the left hand to release the selected object.
            leftHand.interactionManager.SelectExit(leftHand, leftHand.selectTarget);
        }

        // Check if the right hand is holding an object.
        if (rightHand.hasSelection)
        {
            // Force the right hand to release the selected object.
            rightHand.interactionManager.SelectExit(rightHand, rightHand.selectTarget);
        }
    }

    // Start is called before the first frame update.
    void Start()
    {
        // Initialization logic can be added here if needed.
    }

    // Update is called once per frame.
    void Update()
    {
        // Per-frame logic can be added here if needed.
    }
}
