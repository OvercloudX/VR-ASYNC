/*using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class SessionManager : MonoBehaviour
{
    public float sessionDuration = 60f; // Durée en secondes
    private float timer;
    public GameObject switchPlayerScreen; // UI à afficher quand le temps est écoulé
    public XRRayInteractor leftHandInteractor; // Référence au raycast de la main gauche
    public XRRayInteractor rightHandInteractor; // Référence au raycast de la main droite
    public XRInteractorLineVisual leftHandLineVisual; // Pour cacher la ligne du raycast
    public XRInteractorLineVisual rightHandLineVisual;
    private bool sessionActive = true;

    void Start()
    {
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
    }

    public void StartNewSession()
    {
        timer = sessionDuration;
        sessionActive = true;
        switchPlayerScreen.SetActive(false);
    }
}

*/