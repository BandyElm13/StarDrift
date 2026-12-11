using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] GameObject OpenDoor;
    [SerializeField] GameObject closeDoor;
    bool warned;

    void Start()
    {
        if (OpenDoor != null)
            OpenDoor.SetActive(false);
        if (closeDoor != null)
            closeDoor.SetActive(true);
    }

    void Update()
    {
        if (warned || closeDoor == null || !closeDoor.activeInHierarchy)
            return;
        Transform player = StarDriftActors.Player;
        if (player == null)
            return;
        if (Vector3.Distance(player.position, closeDoor.transform.position) > 2.2f)
            return;
        warned = true;
        string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (scene.Contains("Level2"))
            StarDriftEvents.Say("That door stays shut. Read the board — section 3 has no hint on purpose.");
        else
            StarDriftEvents.Say("The door is shut.");
        AudioBus.Play("door", closeDoor.transform.position, 0.8f, 0.35f);
    }
}
