using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI cointext;
    public static int T_Coins = 0;
    public static HashSet<string> collectedCoins = new HashSet<string>();

    public TextMeshProUGUI CoinLabel => cointext;

    void Start()
    {
        if (cointext != null)
            cointext.text = T_Coins.ToString();
    }

    public void displaycollectCoins()
    {
        if (cointext != null)
            cointext.text = T_Coins.ToString();
        StarDriftEvents.RaiseCoin();
        SaveGame.SyncFromInventory();
    }
}
