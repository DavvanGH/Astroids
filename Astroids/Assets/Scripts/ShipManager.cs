using UnityEngine;
using UnityEngine.InputSystem;

public class ShipManager : MonoBehaviour
{
    [SerializeField] float MoveSpeed = 5f;
    [SerializeField] float RotationSpeed = 100f;

    Rigidbody2D PlayerRb;

    private void Start()
    {
        PlayerRb = GetComponent<Rigidbody2D>();
        PlayerRb.linearDamping = 3f;
    }
    private void FixedUpdate()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            transform.Rotate(0, 0, RotationSpeed * Time.fixedDeltaTime);
        }

        if (Keyboard.current.dKey.isPressed)
        {
            transform.Rotate(0, 0, -RotationSpeed * Time.fixedDeltaTime);
        }

        if (Keyboard.current.wKey.isPressed)
        {
            PlayerRb.AddForce(transform.up * MoveSpeed);
        }
    }
}