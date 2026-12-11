using UnityEngine;

public class T_Coin : MonoBehaviour
{
    [SerializeField] float speed = 90f;
    [SerializeField] PlayerInventory playerInventory;
    [SerializeField] string coinID;
    [SerializeField] float magnetRadius = 3.2f;

    Vector3 origin;
    bool taken;

    void Start()
    {
        origin = transform.position;
        if (PlayerInventory.collectedCoins.Contains(coinID))
        {
            gameObject.SetActive(false);
            return;
        }
        StarDriftLook.ApplyEnergy(gameObject, StarDriftWidgets.Gold);
    }

    void Update()
    {
        if (taken)
            return;
        transform.Rotate(Vector3.up, speed * Time.deltaTime, Space.World);
        transform.position = origin + Vector3.up * Mathf.Sin(Time.time * 2.2f + origin.x) * 0.18f;

        Transform player = StarDriftActors.Player;
        if (player == null)
            return;
        float distance = Vector3.Distance(player.position, transform.position);
        if (distance < magnetRadius && distance > 0.2f)
        {
            Vector3 next = Vector3.MoveTowards(transform.position, player.position, Time.deltaTime * 6f);
            transform.position = next;
            origin = next - Vector3.up * Mathf.Sin(Time.time * 2.2f + origin.x) * 0.18f;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (taken || other == null || !other.CompareTag("Player"))
            return;
        taken = true;
        PlayerInventory.T_Coins++;
        if (!string.IsNullOrEmpty(coinID))
            PlayerInventory.collectedCoins.Add(coinID);
        if (playerInventory == null)
            playerInventory = other.GetComponent<PlayerInventory>();
        if (playerInventory == null)
            playerInventory = other.GetComponentInParent<PlayerInventory>();
        if (playerInventory != null)
            playerInventory.displaycollectCoins();
        else
            SaveGame.SyncFromInventory();
        StarDriftVFX.Pickup(transform.position, StarDriftWidgets.Gold);
        AudioBus.Play("coin", transform.position, 0.7f, 0.7f);
        gameObject.SetActive(false);
    }
}
