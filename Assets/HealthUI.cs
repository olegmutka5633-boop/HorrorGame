using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    private Health health;
    [SerializeField] private Image fillImage;
    public void SetHealth(HealthData data)
    {
        fillImage.fillAmount = data.CurrentHp / data.MaxHp;
    }
    void Awake()
    {
        health = GetComponentInParent<Health>();
    }
    void OnEnable()
    {
        health.NewHealthUI += SetHealth;
    }
    void OnDisable()
    {
        health.NewHealthUI -= SetHealth;
    }
}