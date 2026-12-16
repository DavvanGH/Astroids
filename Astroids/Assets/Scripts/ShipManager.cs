using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ShipManager : MonoBehaviour
{
    [SerializeField] float MoveSpeed = 5f;
    [SerializeField] float RotationSpeed = 100f;
    [SerializeField] GameObject ExhaustEffect;
    Rigidbody2D PlayerRb;

    private void Start()
    {
        ExhaustEffect.SetActive(false);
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
            ExhaustEffect.SetActive(true);
            //vänta en tiondel sekund sen sätt exhaust till false
        }
        else
        {
            ExhaustEffect.SetActive(false);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
        SceneManager.LoadScene("Vilgot");
    }
}