using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CannonManager : MonoBehaviour
{
    private Transform core;
    private Transform cannon;
    private XRSocketInteractor socket;

    [SerializeField]
    private Transform newCore;

    [SerializeField]
    private int coreNb;

    // Start is called before the first frame update
    void Start()
    {
        // for(int i = 1; i <= coreNb; i++)
        // {
        //     Vector3 spawnPosition = gameObject.transform.position + new Vector3(0, 0, 0.5f * i); 
        //     Quaternion spawnRotation = Quaternion.identity;
        //     Instantiate(newCore, spawnPosition, spawnRotation);
        // }
        // foreach (Transform child in transform)
        // {
        //     if (child.name == "Cannon")
        //     {
        //         cannon = child;
        //         foreach (Transform inChild in cannon)
        //         {
        //             if (inChild.name.Equals("SpawnPoint"))
        //             {
        //                 socket = inChild.GetComponent<XRSocketInteractor>();
        //             }
        //         }
        //     }
        // }

        // if (socket != null)
        // {
        //     socket.selectEntered.AddListener(OnBulletInserted);
        // }
    }


    public void OnBulletInserted(SelectEnterEventArgs args)
    {
        Debug.Log("Bullet inserted");
        core = args.interactableObject.transform;
        PerformAction();
        if(LayerMask.LayerToName(args.interactableObject.transform.gameObject.layer).Equals("Core"))
        {
            Debug.Log("Core inserted2");
            core = args.interactableObject.transform;
            PerformAction();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void PerformAction()
    {
        // Rigidbody rg = core.GetComponent<Rigidbody>();
        // if (rg.isKinematic)
        // {
        //     rg.isKinematic = false;
        // }
        // Vector3 force = cannon.transform.forward;
        // float intensity = 15f;

        // var interactable = core.GetComponent<IXRSelectInteractable>();
        // socket.interactionManager.SelectExit(socket, interactable);

        // rg.AddForce(force * intensity, ForceMode.Impulse);
    }
}
