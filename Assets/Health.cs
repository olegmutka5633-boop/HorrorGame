using UnityEngine;
using System;
public class Health : MonoBehaviour, IDamageable
{
    public event Action<HealthData> NewHealthUI;
    public event Action IsDie; 
    public static event Action OnAnyDie;
    [SerializeField] private float hp;
    public float Hp => hp;
    [SerializeField] private float _maxHp;
    void Awake()
    {
        hp = _maxHp;
    }
    public void TakeDamage(float damage)
    {
        if (hp <= 0) return;
        hp = Mathf.Max(hp - damage, 0);
        HealthData data = new HealthData
        {
            CurrentHp = hp,
            MaxHp = _maxHp
        };
        NewHealthUI?.Invoke(data);
        if (hp > 0) return;
        if (TryGetComponent<Player>(out _))
        {
            Time.timeScale = 0f;
            var pause = FindFirstObjectByType<Pause>();
            if (pause != null) pause.enabled = false;
            return;
        }
        OnAnyDie?.Invoke();
        IsDie?.Invoke();
        Destroy(gameObject);
    }
    public void Heal(float amount)
    {
        if (hp <= 0 || hp >= _maxHp) return;
        hp = Mathf.Min(hp + amount, _maxHp);
        HealthData data = new HealthData
        {
            CurrentHp = hp,
            MaxHp = _maxHp
        };
        NewHealthUI?.Invoke(data);
    }
 } 
    

