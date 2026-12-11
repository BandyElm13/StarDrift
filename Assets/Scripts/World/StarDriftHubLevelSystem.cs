using UnityEngine;

public class StarDriftHubLevelSystem : MonoBehaviour
{
    public PlayerInventory playerInventory;
    [SerializeField] GameObject ToLevelOne;
    [SerializeField] GameObject ToLevelTwo;
    [SerializeField] GameObject ToLevelThree;
    [SerializeField] GameObject ToLevelFour;
    [SerializeField] GameObject ToLevelFive;
    [SerializeField] GameObject ToLevelSix;
    [SerializeField] GameObject ToLevelFinal;

    readonly int[] costs = { 1, 4, 7, 10, 13, 16, 19 };
    GameObject[] portals;
    bool[] wasOpen;
    bool ready;
    Transform board;

    void Start()
    {
        portals = new[] { ToLevelOne, ToLevelTwo, ToLevelThree, ToLevelFour, ToLevelFive, ToLevelSix, ToLevelFinal };
        wasOpen = new bool[portals.Length];
        for (int i = 0; i < portals.Length; i++)
        {
            if (portals[i] != null)
                portals[i].SetActive(false);
        }
        BuildBoard();
    }

    void Update()
    {
        int coins = PlayerInventory.T_Coins;
        for (int i = 0; i < portals.Length; i++)
        {
            if (portals[i] == null)
                continue;
            bool open = coins >= costs[i];
            if (!ready)
            {
                portals[i].SetActive(open);
                wasOpen[i] = open;
                continue;
            }
            if (open && !wasOpen[i])
            {
                portals[i].SetActive(true);
                wasOpen[i] = true;
                StarDriftVFX.Pickup(portals[i].transform.position, StarDriftWidgets.Violet);
                AudioBus.Play("portal", portals[i].transform.position, 0.4f, 0.8f);
                StarDriftEvents.Say("A new gate is open.");
            }
            else if (open)
            {
                portals[i].SetActive(true);
            }
        }
        ready = true;
        RefreshBoard(coins);
    }

    void BuildBoard()
    {
        var canvas = StarDriftWidgets.ScreenCanvas("Hub Progress", 15);
        board = canvas.transform;
        var panel = StarDriftWidgets.Panel(board, new Vector2(0.02f, 0.55f), new Vector2(0.28f, 0.96f), StarDriftWidgets.Ink);
        panel.gameObject.name = "Progress";
        var label = StarDriftWidgets.Label(panel, "StarDrift Hub", 20f, Color.white, TMPro.TextAlignmentOptions.TopLeft);
        label.gameObject.name = "ProgressText";
        BuildShop(board);
    }

    void BuildShop(Transform parent)
    {
        var panel = StarDriftWidgets.Panel(parent, new Vector2(0.72f, 0.45f), new Vector2(0.98f, 0.96f), StarDriftWidgets.Ink);
        var layout = panel.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        layout.spacing = 8f;
        layout.padding = new RectOffset(10, 10, 10, 10);
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        StarDriftWidgets.Label(panel, "Upgrades", 28f, StarDriftWidgets.Gold);
        StarDriftWidgets.Button(panel, "Max Health +15  (3)", () => BuyHealth(), 320f, 48f);
        StarDriftWidgets.Button(panel, "Magazine +5  (3)", () => BuyMag(), 320f, 48f);
        StarDriftWidgets.Button(panel, "Damage +2  (3)", () => BuyDamage(), 320f, 48f);
        StarDriftWidgets.Button(panel, "Faster Healing  (3)", () => BuyHeal(), 320f, 48f);
    }

    void BuyHealth()
    {
        if (!SaveGame.TrySpend(3))
            return;
        SaveGame.Data.bonusHealth += 15;
        SaveGame.Write();
        StarDriftEvents.Say("Your suit can take more hits. Unlocks still count every coin you've ever found.");
    }

    void BuyMag()
    {
        if (!SaveGame.TrySpend(3))
            return;
        SaveGame.Data.bonusMagazine += 5;
        SaveGame.Write();
        StarDriftEvents.Say("The magazine is larger.");
    }

    void BuyDamage()
    {
        if (!SaveGame.TrySpend(3))
            return;
        SaveGame.Data.bonusDamage += 2;
        SaveGame.Write();
        StarDriftEvents.Say("The gun hits harder.");
    }

    void BuyHeal()
    {
        if (!SaveGame.TrySpend(3))
            return;
        SaveGame.Data.healRateMultiplier = Mathf.Max(0.45f, SaveGame.Data.healRateMultiplier - 0.2f);
        SaveGame.Write();
        StarDriftEvents.Say("Humphrey can patch you up faster.");
    }

    void RefreshBoard(int coins)
    {
        if (board == null)
            return;
        Transform progress = board.Find("Progress");
        if (progress == null)
            return;
        var text = progress.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        if (text == null)
            return;
        text.alignment = TMPro.TextAlignmentOptions.TopLeft;
        text.fontSize = 20f;
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        builder.Append("StarDrift Hub\n");
        builder.Append("T-Coins  ").Append(coins).Append("   Spendable  ").Append(SaveGame.Spendable).Append('\n');
        string[] names = { "Level 1", "Level 2", "Level 3", "Level 4", "Level 5", "Level 6", "Final" };
        for (int i = 0; i < names.Length; i++)
        {
            bool open = coins >= costs[i];
            builder.Append(open ? "OPEN  " : "LOCK  ");
            builder.Append(names[i]).Append("   ").Append(costs[i]).Append(" coins\n");
        }
        text.text = builder.ToString();
    }
}
