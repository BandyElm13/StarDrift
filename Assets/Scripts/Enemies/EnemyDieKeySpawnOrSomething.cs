using UnityEngine;

public class EnemyDieKeySpawnOrSomething : MonoBehaviour
{
    //[SerializeField] private GameObject Enemy;
    [SerializeField] private GameObject key;

    void Start()
    {
        key.SetActive(false);
    }
    public void spawnKey()
    {
        if (key == null)
            return;
        key.transform.SetParent(null);
        key.SetActive(true);
        AudioBus.Play("key", key.transform.position, 0.8f, 0.6f);
    }
}
