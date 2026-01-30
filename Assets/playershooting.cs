using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefabs;
    public float shootingInterval = 0.2f;
    public Vector3 bulletOffset = new Vector3(0f, 0.5f, 0f);

    private float lastBulletTime;

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            UpdateFiring();
        }
    }

    private void UpdateFiring()
    {
        if (Time.time - lastBulletTime > shootingInterval)
        {
            ShootBullet();
            lastBulletTime = Time.time;
        }
    }

    private void ShootBullet()
    {
        Instantiate(
            bulletPrefabs,
            transform.position + bulletOffset,
            transform.rotation
        );
    }
}
