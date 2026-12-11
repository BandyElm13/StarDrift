using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelToLoad : MonoBehaviour
{
    [SerializeField] string level;

    bool busy;

    void OnTriggerEnter(Collider other)
    {
        if (busy || other == null || !other.CompareTag("Player"))
            return;
        busy = true;
        StartCoroutine(Leave());
    }

    IEnumerator Leave()
    {
        string from = SceneManager.GetActiveScene().name;
        if (GameSession.IsLevel(from))
        {
            SaveGame.MarkComplete(from);
            SaveGame.SetBest(from, GameSession.Elapsed);
            yield return Results.Show(from);
        }
        SceneFade.Load(level);
    }
}
