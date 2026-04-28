using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement2D : MonoBehaviour
{
    public float speed = 2f;
    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 moveInput;
    private Vector2 lastMoveDir;

    bool isJumping;
    private float startY;
    private float jumpTmer=0f;
    private float prevHeight = 0f;
    public float jumpHeight=1.5f;
    public float jumpDuration=0.5f;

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

//Jumping
        
        if (!isJumping &&(Keyboard.current.spaceKey.isPressed || Gamepad.current.aButton.isPressed))
        {
            isJumping=true;
            gameObject.layer = LayerMask.NameToLayer("PlayerJump");
            GetComponent<Sorting>().enabled = false;
            jumpTmer=0f;
            startY=transform.position.y;
        }

        if (isJumping)
{
    jumpTmer += Time.deltaTime;
    float t = jumpTmer / jumpDuration;

    float height = Mathf.Sin(t * Mathf.PI) * jumpHeight;

    float deltaHeight = height - prevHeight; // ✅ only add difference

    Vector3 pos = transform.position;
    pos.y += deltaHeight; // ✅ preserves movement + adds jump
    transform.position = pos;

    prevHeight = height;

    if (t >= 1f)
    {
        isJumping = false;
        gameObject.layer = LayerMask.NameToLayer("Default");
        GetComponent<Sorting>().enabled = true;
        prevHeight = 0f;
    }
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