using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private Transform aim;
    [SerializeField] private LayerMask hitMask;
    [Space]
    [SerializeField] private float fireRate = 8f;
    [SerializeField] private float range = 200f;

    private float _cooldown;

    public void UpdateWeapon(float deltaTime, bool shooting)
    {
        _cooldown -= deltaTime;

        if (!shooting || _cooldown > 0f)
            return;

        _cooldown = 1f / fireRate;
        FireHitScan();
    }

    private void FireHitScan()
    {
        if (!Physics.Raycast(aim.position, aim.forward, out var hit, range, hitMask))

            return;

        Debug.DrawLine(aim.position, hit.point, Color.red, 2f);
        Debug.Log($"Hit {hit.collider.name}");
    }
}