using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SessionManager : MonoBehaviour
{
    public float sessionDuration = 60f; 
    private float timer;
    public GameObject switchPlayerScreen; 
    public MonoBehaviour mvtController;
    public XRRayInteractor leftHandInteractor; 
    public XRRayInteractor rightHandInteractor; 
    private bool sessionActive = true;

    void Start()
    {
        Debug.Log("Script entred");
        timer = sessionDuration;
        switchPlayerScreen.SetActive(false);
    }

    void Update()
    {
        if (sessionActive)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                EndSession();
            }
        }
    }

    void EndSession()
    {
        sessionActive = false;
        switchPlayerScreen.SetActive(true);
        mvtController.enabled = false;
        leftHandInteractor.raycastMask = LayerMask.GetMask("UI");
        rightHandInteractor.raycastMask = LayerMask.GetMask("UI");

    }

    public void StartSession()
    {
        timer = sessionDuration;
        sessionActive = true;
        switchPlayerScreen.SetActive(false);
        mvtController.enabled = true;
        leftHandInteractor.raycastMask = LayerMask.GetMask("Everything");
        rightHandInteractor.raycastMask = LayerMask.GetMask("Everything");
    }
}