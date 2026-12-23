using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private string _targetTag;
    [SerializeField] private bool _healBoss;
    private float damage;
    void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = transform.right * _speed;
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.TryGetComponent<Wall>(out _))
        {
            Destroy(gameObject);
            return;
        }
        if (!collider.CompareTag(_targetTag) && !collider.TryGetComponent<Door>(out _)) return;
        collider.TryGetComponent<IDamageable>(out IDamageable target);
        if (target != null)
        { 
            target.TakeDamage(damage);
            if(_healBoss)
            {
                Boss.Instance.Heal(damage * 0.5f);
            }
            Destroy(gameObject);
        }
    }
    public void ChangeDamage(float newDamage)
    {
        damage = newDamage;
    }
}