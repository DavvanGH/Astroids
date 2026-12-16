using UnityEngine;
using UnityEngine.InputSystem;

public class Projectile : MonoBehaviour
{
    public GameObject Bullet;
    public bool IsBullet;
    public float Speed = 10f;
    void Start()
    {
        if (IsBullet)
            Destroy(gameObject, 1f);
    }
    void Update()
    {
        if (IsBullet)
            transform.position += transform.up * Speed * Time.deltaTime;

        else if (Keyboard.current.spaceKey.wasPressedThisFrame)
            Instantiate(Bullet, transform.position, transform.rotation);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (IsBullet && other.CompareTag("Enemy") || other.CompareTag("Asteroid"))
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}