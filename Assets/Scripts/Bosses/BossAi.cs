using UnityEngine;
using UnityEngine.SceneManagement;

public class BossAi : BossController
{
    protected override BossKind Kind
    {
        get
        {
            string scene = SceneManager.GetActiveScene().name;
            string name = gameObject.name.ToLowerInvariant();
            if (name.Contains("6") || scene.Contains("Level6"))
                return BossKind.Artillery;
            if (name.Contains("5") || scene.Contains("Level5"))
                return BossKind.Summoner;
            if (name.Contains("4") || scene.Contains("Level4"))
                return BossKind.Charger;
            if (scene.Contains("Final"))
            {
                if (name.Contains("6")) return BossKind.Artillery;
                if (name.Contains("5")) return BossKind.Summoner;
            }
            return BossKind.Charger;
        }
    }
}
