using UnityEngine;
using System;

public class EnemyReward : MonoBehaviour
{
    private Health health;
    void Awake()
    {
        health = GetComponent<Health>();
    }
    public static event Action<float> ActionReward;
    [SerializeField] private float reward;
    public void OnEnable()
    {
        health.IsDie += Reward;
    }
    public void OnDisable()
    {
        health.IsDie -= Reward;
    }
    public void Reward()
    {
        ActionReward?.Invoke(reward);
    }
}
