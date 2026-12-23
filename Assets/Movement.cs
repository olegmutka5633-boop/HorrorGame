using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField]private Transform _visual;
    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (Input.GetKey(KeyCode.W))
        {
            _visual.rotation = Quaternion.Euler(0, 0, 90);
            transform.Translate(Vector2.up * _speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D))
        {
            _visual.rotation = Quaternion.Euler(0, 0, 0);
            transform.Translate(Vector2.right * _speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S))
        {
            _visual.rotation = Quaternion.Euler(0, 0, -90);
            transform.Translate(Vector2.down * _speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            _visual.rotation = Quaternion.Euler(0, 0, 180);
            transform.Translate(Vector2.left * _speed * Time.deltaTime);
        }

    }
}

