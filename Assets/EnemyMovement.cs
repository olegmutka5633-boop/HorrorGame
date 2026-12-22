using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float _speed;
    void Update()
    {
        if (Player.Instance == null) return;
        if (GetComponent<Boss>() != null) return;
        transform.position = Vector2.MoveTowards(transform.position, Player.Instance.transform.position, _speed * Time.deltaTime);
    }
    public void MoveFromPlayer()
    {
        //if (Player.Instance == null) return;
        transform.position = Vector2.MoveTowards(transform.position, Player.Instance.transform.position, -_speed * Time.deltaTime);
    }

}
