using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


public class ForceDrop : MonoBehaviour
{
    public XRBaseInteractor leftHand;
    public XRBaseInteractor rightHand;

    public void DropAllObjects()
    {
        if (leftHand.hasSelection)
        {
            leftHand.interactionManager.SelectExit(leftHand, leftHand.selectTarget);
        }

        if (rightHand.hasSelection)
        {
            rightHand.interactionManager.SelectExit(rightHand, rightHand.selectTarget);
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
