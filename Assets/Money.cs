using UnityEngine;
using TMPro;

public class Money : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _moneyTxt;
    [SerializeField] private UpgDamage upgDamage;
    [SerializeField] private float _money;
    public float CurrentMoney => _money;
    public void GiveMoney(float reward)
    {
        _money += reward;
    }
    public void TakeMoney(float price)
    {
        _money -= price;
    }
    void OnEnable()
    {
        EnemyReward.ActionReward += GiveMoney;
        upgDamage.PriceDamage += TakeMoney;
    }
    void OnDisable()
    {
        EnemyReward.ActionReward -= GiveMoney;
        upgDamage.PriceDamage -= TakeMoney;
    }
    void Update()
    {
        _moneyTxt.text = _money.ToString() + " money";
    }
}
