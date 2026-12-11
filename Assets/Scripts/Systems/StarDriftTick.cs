using UnityEngine;

public class StarDriftTick : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<StarDriftTick>() != null)
            return;
        var go = new GameObject("StarDrift Tick");
        DontDestroyOnLoad(go);
        go.AddComponent<StarDriftTick>();
    }

    void Update()
    {
        StarDriftInput.Tick();
    }
}
