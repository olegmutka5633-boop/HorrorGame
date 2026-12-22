using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    private Health health;
    [SerializeField] private Image fillImage;
    public void SetHealth(float currentHealt, float maxHealth)
    {
        fillImage.fillAmount = currentHealt / maxHealth;
    }
    void Awake()
    {
        health = GetComponentInParent<Health>();
    }
    void OnEnable()
    {
        health.HealthUI += SetHealth;
    }
    void OnDisable()
    {
        health.HealthUI -= SetHealth;
    }
    
}