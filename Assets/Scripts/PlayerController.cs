using UnityEngine;

using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float pushForce = 50f;
    private ActiveManager manager;

    private Rigidbody rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        manager = GameObject.FindWithTag("GameController").GetComponent<ActiveManager>();
    }

    void Update()
    {
        if (manager.paused)
        {
            moveInput = Vector2.zero;
            
            rb.isKinematic = true;

            return;
        }

        rb.isKinematic = false;

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            horizontal = -1f;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            horizontal = 1f;

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
            vertical = -1f;

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
            vertical = 1f;

        moveInput =
            new Vector2(horizontal, vertical);
    }

    void FixedUpdate()
    {
        if (manager.paused)
            return;

        Vector3 movement =
            new Vector3(
                moveInput.x,
                0f,
                moveInput.y
            );

        movement = movement.normalized;

        rb.MovePosition(
            rb.position +
            movement *
            moveSpeed *
            Time.fixedDeltaTime
        );
        
        rb.AddForce(
            movement * moveSpeed * Time.fixedDeltaTime,
            ForceMode.Impulse
        );

        /* Angle transform. The player now has an invisible box to make
         * the front more flat to try and help with box pushing. The angle must be set based upon the current direction of movement */

        if (movement.magnitude > 0f)
        {
            float angle = Vector2.SignedAngle(moveInput, Vector2.up);
    
            //Debug.Log("Move: " + moveInput + " | Rotation: " + angle);
    
            rb.rotation = Quaternion.Euler(0, angle, 0);
        }
    }

    public void ResetPlayer()
    {
        Transform resetPoint = GameObject.FindWithTag("ResetPoint").GetComponent<Transform>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.position = resetPoint.position;
            rb.rotation = resetPoint.rotation;
        }
    }
}
