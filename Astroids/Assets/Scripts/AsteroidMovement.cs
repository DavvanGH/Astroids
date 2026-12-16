using UnityEngine;

public class AsteroidMovement : MonoBehaviour
{
    Rigidbody2D asteroidRb;
    [SerializeField] float moveSpeed;
    [SerializeField] Transform cameraTransform;
    Vector2 randomDirection;
    void Start()
    {
        
        asteroidRb = GetComponent<Rigidbody2D>();
        cameraTransform = FindAnyObjectByType<Camera>().transform;
        Vector3 AsteroidPos = cameraTransform.transform.position;
        AsteroidPos.z = 0;
        Vector2 direction = AsteroidPos - transform.position ;
        randomDirection.x = direction.x - Random.Range(0, 10);
        randomDirection.y = direction.y - Random.Range(0, 10);
        transform.right = randomDirection;
        asteroidRb.linearVelocity = transform.right * moveSpeed;
    }
    



}
