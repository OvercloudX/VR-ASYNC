using UnityEngine;

public class CannonPusher : MonoBehaviour
{
    public float pushForce = 2f; 
    private GameObject cannon;

    void OnControllerColliderHit (ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("FullCannon")) 
        {
            cannon = hit.gameObject;
            Rigidbody rb = cannon.GetComponent<Rigidbody>();
            
            if (rb != null)
            {
                Vector3 pushDirection = hit.controller.velocity.normalized; 
                
                rb.AddForce(pushDirection * pushForce, ForceMode.Impulse);
                /*
                // Synchroniser les enfants
                Rigidbody[] childRigidbodies = piano.GetComponentsInChildren<Rigidbody>();
                foreach (Rigidbody childRb in childRigidbodies)
                {
                    if (childRb != rb) // Ne pas inclure le parent
                    {
                        // Ajouter un FixedJoint pour lier l'enfant au parent
                        FixedJoint joint = childRb.gameObject.AddComponent<FixedJoint>();
                        joint.connectedBody = rb;
                    }
                }
                */
            }
        }
    }
}



