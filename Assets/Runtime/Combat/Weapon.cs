using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private Transform aim;
    [SerializeField] private LayerMask hitMask;
    [Space]
    [SerializeField] private float fireRate = 8f;
    [SerializeField] private float range = 200f;

    private float _cooldown;

    // decides when to fire
    public void UpdateWeapon(float deltaTime, bool shooting)
    {
        _cooldown -= deltaTime;

        if (!shooting || _cooldown > 0f)
            return;

        _cooldown = 1f / fireRate;
        Fire();
    }

    // sends one hitscan shot
    private void Fire()
    {
        if (!Physics.Raycast(aim.position, aim.forward, out var hit, range, hitMask))
            return;

        Debug.DrawRay(hit.point, hit.normal, Color.red, 2f);
        Debug.DrawLine(aim.position, hit.point, Color.yellow, 2f);
        Debug.Log($"Hit {hit.collider.name}");
    }
}