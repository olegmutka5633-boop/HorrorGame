using UnityEngine;

public class Pistol : MonoBehaviour
{
    [SerializeField] private UpgDamage upgDamage;
    [SerializeField] private Bullet bullet;
    [SerializeField] private Transform firePos;
    public Transform FirePos => firePos;
    [SerializeField] private float _damage;
    public float Damage => _damage;
    private Rigidbody2D rb;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
      
    }
    public void Shoot(Vector2 pos)
    {
        firePos.right = pos;
        Bullet b = Instantiate(bullet, firePos.position, firePos.rotation);
        b.ChangeDamage(_damage);
    }
    public void Change(float howMany)
    {
        Debug.Log($"{_damage} damage before");
        _damage += howMany;
        Debug.Log($"{_damage} damage after");
    }
    void OnEnable()
    {
        if (upgDamage == null) return;
        upgDamage.NewDamage += Change;
    }
    void OnDisable()
    {
        if (upgDamage == null) return;
        upgDamage.NewDamage -= Change;
    }
}
