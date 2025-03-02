using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CannonManager : MonoBehaviour
{
    private Transform cannon;
    private XRSocketInteractor socket;
    

    // Start is called before the first frame update
    void Start()
    {
        foreach (Transform child in GameObject.Find("FullCannon").transform)
        {
            if (child.name == "Cannon")
            {
                cannon = child;
            }
            else if (child.name == "SpawnPoint")
            {
                socket = child.GetComponent<XRSocketInteractor>();
            }
        }

        if (socket != null)
        {
            socket.selectEntered.AddListener(OnBulletInserted);
        }
    }


    private void OnBulletInserted(SelectEnterEventArgs args)
    {
        if (args.interactableObject.transform == transform) 
        {
            PerformAction();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void PerformAction()
    {
        Rigidbody rg = GetComponent<Rigidbody>();
        if (rg.isKinematic)
        {
            rg.isKinematic = false;
        }
        Vector3 force = cannon.transform.forward;
        float intensity = 50f;

        var interactable = GetComponent<IXRSelectInteractable>();
        socket.interactionManager.SelectExit(socket, interactable);
        rg.AddForce(force * intensity, ForceMode.Impulse);
    }
}
