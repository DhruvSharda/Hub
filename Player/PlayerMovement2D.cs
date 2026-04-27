using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement2D : MonoBehaviour
{
    public float speed = 2f;
    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 moveInput;
    private Vector2 lastMoveDir;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        Vector2 input = Vector2.zero;

        // 🎮 Gamepad
        if (Gamepad.current != null)
        {
            input = Gamepad.current.leftStick.ReadValue();

            if (input.magnitude < 0.2f)
                input = Vector2.zero;
        }

        // ⌨️ Keyboard
        Vector2 keyboardInput = Vector2.zero;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            keyboardInput.x = -1;
        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            keyboardInput.x = 1;

        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            keyboardInput.y = -1;
        else if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            keyboardInput.y = 1;

        if (keyboardInput != Vector2.zero)
            input = keyboardInput;

        // 🔹 Final movement input
        moveInput = input.normalized;

        // 🔹 Store last direction for idle facing
        if (moveInput != Vector2.zero)
        {
            lastMoveDir = moveInput;
        }

        // 🎬 Animator
        animator.SetFloat("moveX", lastMoveDir.x);
        animator.SetFloat("moveY", lastMoveDir.y);
        animator.SetFloat("speed", moveInput.sqrMagnitude);


        // Let Animator Controller handle idle instead
        animator.speed = 1f;

        if (moveInput == Vector2.zero)
        {
            AnimatorStateInfo state=animator.GetCurrentAnimatorStateInfo(0);
            animator.Play(state.fullPathHash,0,0f);
            animator.speed=0f;
        }
        // 🔄 Flip (use last direction for correct idle facing)
        if (lastMoveDir.x > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (lastMoveDir.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * speed;
    }
}