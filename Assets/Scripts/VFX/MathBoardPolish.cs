using UnityEngine;

public class MathBoardPolish : MonoBehaviour
{
    void Start()
    {
        var texts = FindObjectsByType<TMPro.TMP_Text>(FindObjectsSortMode.None);
        for (int i = 0; i < texts.Length; i++)
        {
            TMPro.TMP_Text text = texts[i];
            if (text == null || string.IsNullOrEmpty(text.text))
                continue;
            if (!text.text.Contains("Section 1") && !text.text.Contains("No Hint"))
                continue;
            text.fontSize = Mathf.Max(text.fontSize, 7f);
            text.color = new Color(0.95f, 0.95f, 1f);
            text.outlineWidth = 0.18f;
            text.outlineColor = new Color(0.08f, 0.04f, 0.16f);
            text.alignment = TMPro.TextAlignmentOptions.Center;
        }
        Destroy(gameObject);
    }
}