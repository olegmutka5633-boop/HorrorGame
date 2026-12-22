using UnityEngine;

public class Door : MonoBehaviour, IDamageable
{
    private SpawnEnemys spawnEnemy;
    public static int LvlDoor { get; private set; }
    [SerializeField] private int indexDoor;
    private int mount;
    void Start()
    {
        spawnEnemy = SpawnEnemys.Instance;
    }
    void OnEnable()
    {
        Health.OnAnyDie += CanOpen;
    }
    void OnDisable()
    {
        Health.OnAnyDie -= CanOpen;
    }
    public void CanOpen()
    {
        if (indexDoor != LvlDoor) return;
        mount++;
    }
    public void TakeDamage(float damage)
    {
        if (LvlDoor >= spawnEnemy.CountEnemy.Length) return;
        if (mount == spawnEnemy.CountEnemy[LvlDoor] && indexDoor == LvlDoor)
        {
            LvlDoor++;
            spawnEnemy.StartCoroutine(spawnEnemy.SpawnEnemy());
            Destroy(gameObject);
        }
    }
}
