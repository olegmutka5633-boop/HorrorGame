using UnityEngine;

public class Sword : MonoBehaviour
{
    [SerializeField] private float damage;
    private Health playerHealth;
    void Start()
    {
        if (Player.Instance != null)
        {
            Player.Instance.TryGetComponent(out playerHealth);
            return;
        }
        Player player = FindAnyObjectByType<Player>();
        playerHealth = player.GetComponent<Health>();
    }
    public void SwordAttack()
    {
        playerHealth.TakeDamage(damage);
    }
}
