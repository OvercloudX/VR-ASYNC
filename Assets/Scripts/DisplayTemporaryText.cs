using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisplayTemporaryText : MonoBehaviour
{
    // Reference to the TextMeshPro component
    private TMPro.TextMeshPro textMeshPro;

    // Reference to a GameObject (e.g., a sphere) to show/hide
    public GameObject sphere;

    // Start is called before the first frame update
    void Start()
    {
        // Get the TextMeshPro component attached to the same GameObject
        textMeshPro = GetComponent<TMPro.TextMeshPro>();
    }

    // Update is called once per frame (currently unused)
    void Update()
    {
    }

    // Displays the given text for a specified number of seconds
    public void DisplayTextForSeconds(string text, float seconds)
    {
        // Set the text of the TextMeshPro component
        textMeshPro.text = text;

        // Start a coroutine to fade out the text after the specified duration
        StartCoroutine(FadeOutText(seconds));
    }

    // Coroutine to fade out the text over a given duration
    IEnumerator FadeOutText(float seconds)
    {
        // Store the original color of the text
        Color originalColor = textMeshPro.color;

        // Gradually interpolate the text color to transparent over the duration
        for (float t = 0.01f; t < seconds; t += Time.deltaTime)
        {
            textMeshPro.color = Color.Lerp(originalColor, Color.clear, Mathf.Min(1, t / seconds));
            yield return null; // Wait for the next frame
        }

        // Clear the text and reset the color to the original
        textMeshPro.text = "";
        textMeshPro.color = originalColor;
    }

    // Makes the sphere GameObject visible
    public void showRecording()
    {
        sphere.SetActive(true);
    }

    // Hides the sphere GameObject
    public void hideRecording()
    {
        sphere.SetActive(false);
    }
}
