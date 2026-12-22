using UnityEngine;
using System;
public class Health : MonoBehaviour, IDamageable
{
    public event Action<float,float> HealthUI;
    public event Action IsDie; 
    public static event Action OnAnyDie;
    [SerializeField] private float hp;
    public float Hp => hp;
    [SerializeField] private float maxHp;
    void OnEnable()
    {
        hp = maxHp;
    }
    public void TakeDamage(float damage)
    {
        if (hp <= 0) return;
        hp = Mathf.Max(hp - damage, 0);
        HealthUI?.Invoke(hp, maxHp);
        if (hp > 0) return;  
        if (GetComponent<Player>() != null)
        {
            Time.timeScale = 0f;
            return;
        }
        OnAnyDie?.Invoke();
        IsDie?.Invoke();
        Destroy(gameObject);
    }
    public void Heal(float amount)
    {
        if (hp <= 0 || hp >= maxHp) return;
        hp = Mathf.Min(hp + amount, maxHp);
    }
 } 
    

