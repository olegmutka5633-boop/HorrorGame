using UnityEngine;
using System;
using TMPro;

public class UpgDamage : MonoBehaviour
{
    [SerializeField] private Pistol pistol;
    [SerializeField] private TextMeshPro _priceDamageTxt;
    [SerializeField] private TextMeshPro _giveDamageTxt;
    [SerializeField] private float _priceDamage;
    [SerializeField] private Money _money;
    [SerializeField] private float _giveDamage;
    public event Action<float> PriceDamage;
    public event Action<float> NewDamage;
    private float _finalDamage;
    public void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.GetComponent<Player>())
        {
            if (_money.CurrentMoney >= _priceDamage)
            {
                PriceDamage?.Invoke(_priceDamage);
                NewDamage?.Invoke(_giveDamage);
            }
        }
    }
    void Update()
    {
        _priceDamageTxt.text = "Price upgrade damage " + _priceDamage.ToString();
        _finalDamage = pistol.Damage + _giveDamage;
        _giveDamageTxt.text = pistol.Damage + "=> " + _finalDamage.ToString();
    }
}
