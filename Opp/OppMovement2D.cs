using System.Collections.Generic;
using UnityEngine;

public class OpponentMovement2D : MonoBehaviour
{
    public float speed = 2f;
    public float stopDistance = 0.6f;

    private Vector2 lastPosition;
    private float stuckTimer;

    public float stuckThreshold = 0.01f;
    public float stuckTime = 0.2f;

    public Transform target;
    public LayerMask obstacleMask;
    public Pathfinding pathfinding;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 moveInput;
    private Vector2 lastMoveDir;

    public float checkDistance = 0.5f;
    public float radius = 0.2f;

    private List<Vector2> path;
    private int pathIndex;
    private bool usingPath;

    // 🔥 NEW: CHASE RADIUS SYSTEM
    public float chaseRadius = 5f;
    public float stopChaseRadius = 6f;
    private bool isChasing;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (target == null) return;

        Vector2 currentPos = rb.position;
        Vector2 toTarget = (Vector2)target.position - currentPos;

        float dist = toTarget.magnitude;

        // 🔥 NEW: CHASE LOGIC (ADDED)
        if (!isChasing && dist <= chaseRadius)
            isChasing = true;
        else if (isChasing && dist >= stopChaseRadius)
            isChasing = false;

        if (!isChasing)
{
    moveInput = Vector2.zero;
    usingPath = false;
    path = null;

    animator.SetFloat("speed", 0f);

    // 🔥 NEW: FREEZE ANIMATION AT FIRST FRAME
    AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
    animator.Play(state.fullPathHash, 0, 0f);
    animator.speed = 0f;

    return;
}

        float dist2 = dist; // 🔥 keep original flow untouched
        bool isStopping = dist2 <= stopDistance;

        // =========================
        // 🛑 STOP (HARD STOP FIX)
        // =========================
        if (isStopping)
        {
            moveInput = Vector2.zero;
            usingPath = false;
            path = null;
        }
        else
        {
            Vector2 desired = toTarget.normalized;

            RaycastHit2D hit = Physics2D.CircleCast(
                currentPos,
                radius,
                desired,
                checkDistance,
                obstacleMask
            );

            if (hit.collider != null)
            {
                Vector2 targetPos = target.position;

                Collider2D targetHit = Physics2D.OverlapCircle(targetPos, 0.3f, obstacleMask);

                if (targetHit != null)
                {
                    Vector2 closest = targetHit.ClosestPoint(targetPos);
                    Vector2 away = (targetPos - closest).normalized;
                    targetPos += away * 0.5f;
                }

                if (!usingPath)
                {
                    path = pathfinding.FindPath(currentPos, targetPos);
                    pathIndex = 0;
                    usingPath = true;
                }

                if (path != null && pathIndex < path.Count)
                {
                    Vector2 next = path[pathIndex];
                    Vector2 dir = (next - currentPos).normalized;

                    moveInput = Vector2.Lerp(moveInput, dir, 8f * Time.deltaTime);

                    if (Vector2.Distance(currentPos, next) < 0.3f)
                        pathIndex++;
                }
                else
                {
                    usingPath = false;
                }
            }
            else
            {
                usingPath = false;
                path = null;

                moveInput = Vector2.Lerp(moveInput, desired, 8f * Time.deltaTime);
            }
        }

        if (isStopping && moveInput.magnitude < 0.05f)
        {
            moveInput = Vector2.zero;
        }

        if (moveInput.magnitude > 0.05f)
            lastMoveDir = moveInput.normalized;

        animator.SetFloat("moveX", lastMoveDir.x);
        animator.SetFloat("moveY", lastMoveDir.y);
        animator.SetFloat("speed", moveInput.magnitude);

        if (isStopping)
        {
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
            animator.Play(state.fullPathHash, 0, 0f);
            animator.speed = 0f;
        }
        else
        {
            animator.speed = 1f;
        }

        if (lastMoveDir.x > 0.1f)
            transform.localScale = new Vector3(1, 1, 1);
        else if (lastMoveDir.x < -0.1f)
            transform.localScale = new Vector3(-1, 1, 1);

        // =========================
        // 🔥 STUCK DETECTION SYSTEM
        // =========================

        float movedDist = Vector2.Distance(currentPos, lastPosition);

        if (moveInput.magnitude > 0.1f && movedDist < stuckThreshold)
        {
            stuckTimer += Time.deltaTime;

            if (stuckTimer > stuckTime)
            {
                Vector2 toTargetDir = ((Vector2)target.position - currentPos).normalized;

                Vector2[] dirs = new Vector2[]
                {
                    moveInput,
                    new Vector2(-moveInput.y, moveInput.x),
                    new Vector2(moveInput.y, -moveInput.x),
                    -moveInput,
                    (moveInput + toTargetDir).normalized,
                    (moveInput - toTargetDir).normalized,
                    (new Vector2(-moveInput.y, moveInput.x) + toTargetDir).normalized,
                    (new Vector2(moveInput.y, -moveInput.x) + toTargetDir).normalized
                };

                Vector2 bestDir = Vector2.zero;
                float bestScore = float.MinValue;

                foreach (Vector2 dir in dirs)
                {
                    Vector2 norm = dir.normalized;

                    RaycastHit2D hit2 = Physics2D.CircleCast(
                        currentPos,
                        radius,
                        norm,
                        checkDistance * 0.8f,
                        obstacleMask
                    );

                    if (hit2.collider != null)
                        continue;

                    float score = Vector2.Dot(norm, toTargetDir);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestDir = norm;
                    }
                }

                if (bestDir == Vector2.zero)
                {
                    Collider2D col = Physics2D.OverlapCircle(currentPos, radius, obstacleMask);

                    if (col != null)
                    {
                        Vector2 closest = col.ClosestPoint(currentPos);
                        Vector2 away = (currentPos - closest).normalized;

                        bestDir = (away + toTargetDir * 0.3f).normalized;
                    }
                }

                if (bestDir != Vector2.zero)
                {
                    moveInput = Vector2.Lerp(moveInput, bestDir, 0.7f);
                }

                if (usingPath)
                {
                    pathIndex = Mathf.Min(pathIndex + 1, path.Count - 1);
                }
                else
                {
                    usingPath = false;
                    path = null;
                }

                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }

        lastPosition = currentPos;
    }

    void FixedUpdate()
    {
        if (moveInput.sqrMagnitude < 0.0001f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.MovePosition(rb.position + moveInput * speed * Time.fixedDeltaTime);
    }
}