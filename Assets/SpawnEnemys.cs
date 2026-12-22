using UnityEngine;
using System.Collections;

public class SpawnEnemys : MonoBehaviour
{
    public static SpawnEnemys Instance { get; private set; }
    [SerializeField] private Transform[] _enemyPosSpawn;
    [SerializeField] private GameObject _enemy;
    [SerializeField] private int[] _countEnemy;
    [SerializeField] private GameObject _boss;
    [SerializeField] private Transform _bossPos;
    [SerializeField] private Zona _zona;
    private int _enemyCountWhenBossX1;
    private int _bossCount = 1;
    public int[] CountEnemy => _countEnemy;
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        StartCoroutine(SpawnEnemy());
    }
    void OnEnable()
    {
        _zona.BossZona += SpawnBoss;
    }
    void OnDisable()
    {
        _zona.BossZona -= SpawnBoss;
    }
    public IEnumerator SpawnEnemy()
    {
        if (Door.LvlDoor < _countEnemy.Length)
        {
            if (Door.LvlDoor < _enemyPosSpawn.Length)
            {
                for (int i = 0; i < _countEnemy[Door.LvlDoor]; i++)
                {
                    Instantiate(_enemy, _enemyPosSpawn[Door.LvlDoor].position, transform.rotation);
                    yield return new WaitForSeconds(2f);
                }
            }
         }
     }
    public void SpawnBoss()
    {
        if (_bossCount >= 2) return;
        _bossCount++;
        Instantiate(_boss, _bossPos.position, transform.rotation);
    }
    public IEnumerator SpawnEnemyWhenBoss()
    {
        while (true)
        {
            if (Boss.Instance != null && _enemyCountWhenBossX1 < Boss.Instance.EnemyCountWhenBossX2)
            {
                _enemyCountWhenBossX1++;
                Vector3 enemyPosUp = Boss.Instance.transform.position + new Vector3(0, 4, 0);
                Vector3 enemyPosDown = Boss.Instance.transform.position + new Vector3(0, -4, 0);
                Instantiate(_enemy, enemyPosUp, transform.rotation);
                Instantiate(_enemy, enemyPosDown, transform.rotation);
            }
            yield return new WaitForSeconds(5f);
        }
    }
}
