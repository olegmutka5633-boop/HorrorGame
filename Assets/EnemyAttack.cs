using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    private Attack attack;
    private Sword sword;
    void Awake()
    {
        attack = GetComponent<Attack>();
        sword = GetComponent<Sword>();
    }
    void Update()
    {
        if (Player.Instance == null) return; 
        float beetweenPos = Vector2.Distance(transform.position, Player.Instance.transform.position);
        if (beetweenPos > 5f) return;
        if (!attack.TryAttack()) return;
        sword.SwordAttack();
    }
}
