using UnityEngine;

public class AsteroidMovement : MonoBehaviour
{
    Rigidbody2D asteroidRb;
    [SerializeField] float moveSpeed;
    [SerializeField] Transform cameraTransform;

    void Start()
    {
        asteroidRb = GetComponent<Rigidbody2D>();
        cameraTransform = FindAnyObjectByType<Camera>().transform;
        Vector3 AsteroidPos = cameraTransform.transform.position;
        AsteroidPos.z = 0;
        Vector2 direction = AsteroidPos - transform.position;
        transform.right = direction;
        asteroidRb.linearVelocity = transform.right * moveSpeed;
    }
    



}
