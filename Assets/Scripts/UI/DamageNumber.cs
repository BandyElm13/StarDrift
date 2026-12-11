using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    float life = 0.7f;

    public static void Spawn(Vector3 position, float amount)
    {
        var go = new GameObject("Damage");
        go.transform.position = position + Vector3.up * 0.4f;
        var text = go.AddComponent<TMPro.TextMeshPro>();
        text.font = StarDriftWidgets.Font;
        text.fontSize = 4f;
        text.alignment = TMPro.TextAlignmentOptions.Center;
        text.color = StarDriftWidgets.Gold;
        text.text = Mathf.RoundToInt(amount).ToString();
        go.AddComponent<DamageNumber>();
    }

    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime;
        if (Camera.main != null)
            transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);
        life -= Time.deltaTime;
        if (life <= 0f)
            Destroy(gameObject);
    }
}
