using Microsoft.Psi.Arrays;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SendMessage : MonoBehaviour
{
    public PsiStringExporter exporter;
    public string message;
    // Start is called before the first frame update
    public void Update()
    {
        message = "hello world";
        exporter.Post(message);
        Debug.Log("message sent");
    }

}

