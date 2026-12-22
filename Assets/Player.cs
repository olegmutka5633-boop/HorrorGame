using UnityEngine;
using UnityEngine.EventSystems;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    private Pistol pistol;
    private Attack attack;
    void Awake()
    {
        Instance = this;
        attack = GetComponent<Attack>();
        pistol = GetComponent<Pistol>();
    }
    void Update()
    {
        if (Time.timeScale == 0f || EventSystem.current.IsPointerOverGameObject()) return;
        if (!Input.GetMouseButtonDown(0)) return;
        if (!attack.TryAttack()) return;
        pistol.Shoot(Vector2.right);
    }
}
