using UnityEngine;
using UnityEngine.SceneManagement;

public static class StarDriftActors
{
    static Transform player;

    public static Transform Player
    {
        get
        {
            if (player == null)
            {
                var go = GameObject.FindGameObjectWithTag("Player");
                if (go != null)
                    player = go.transform;
            }
            return player;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded += (_, __) => player = null;
    }
}
