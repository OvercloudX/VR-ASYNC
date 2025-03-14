using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisplayTemporaryText : MonoBehaviour
{

    private TMPro.TextMeshPro textMeshPro;
    public GameObject sphere;

    // Start is called before the first frame update
    void Start()
    {
        textMeshPro = GetComponent<TMPro.TextMeshPro>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisplayTextForSeconds(string text, float seconds)
    {
        textMeshPro.text = text;
        StartCoroutine(FadeOutText(seconds));
    }

    IEnumerator FadeOutText(float seconds)
    {
        Color originalColor = textMeshPro.color;
        for (float t = 0.01f; t < seconds; t += Time.deltaTime)
        {
            textMeshPro.color = Color.Lerp(originalColor, Color.clear, Mathf.Min(1, t / seconds));
            yield return null;
        }
        textMeshPro.text = "";
        textMeshPro.color = originalColor;
    }

    public void showRecording()
    {
        sphere.SetActive(true);
    }

    public void hideRecording()
    {
        sphere.SetActive(false);
    }
}
