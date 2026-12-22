using UnityEngine;

public class Attack : MonoBehaviour
{
    private float _cooldown;
    [SerializeField] private float timeWait;
    public bool TryAttack()
    {
        if (_cooldown > Time.time) return false;
        _cooldown = Time.time + timeWait;
        return true;
    }
}
