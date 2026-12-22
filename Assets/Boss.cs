using Unity.VisualScripting;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [SerializeField] private int _enemyCountWhenBossX2;
    public int EnemyCountWhenBossX2 => _enemyCountWhenBossX2;
    public static Boss Instance { get; private set; }
    private float cooldown;
    private Rigidbody2D rb;
    private Attack attack;
    private Pistol pistol;
    private Health health;
    private EnemyMovement enemyMovement;
    void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        attack = GetComponent<Attack>();
        pistol = GetComponent<Pistol>();
        health = GetComponent<Health>();
        enemyMovement = GetComponent<EnemyMovement>();
    }
    void Start()
    {
        SpawnEnemys.Instance.StartCoroutine(SpawnEnemys.Instance.SpawnEnemyWhenBoss());
    }
    public void BossAttack()
    {
        Vector3 playerPos = Player.Instance.transform.position - pistol.FirePos.position;
        pistol.Shoot(playerPos);
    }
    void Update()
    {
        if (attack.TryAttack())
        { 
           BossAttack();
        }
        if (health.Hp < 100) enemyMovement.MoveFromPlayer();
    }
    public void Heal(float amount)
    {
        health.Heal(amount);
    }
}
