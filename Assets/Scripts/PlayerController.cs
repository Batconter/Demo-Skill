using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 7f;
    public float jumpForce = 9f;

    [Header("Flight")]
    public float flightSpeed = 12f;
    public float mana = 100f;
    public float manaMax = 100f;
    public float manaDrainPerSec = 10f;
    public float manaRegenPerSec = 20f;

    [Header("Circle Attack")]
    public float fullRotationsNeeded = 2f;   // два круга
    private float angleAccum = 0f;
    private Vector2 lastDir;

    Rigidbody2D rb;
    Collider2D col;

    bool readyToFly = false;   // пробел один раз
    bool isFlying = false;

    bool grounded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        lastDir = Vector2.right;
    }

    void Update()
    {
        HandleJumpInput();
        HandleFlightInput();
        HandleMana();
    }

    void FixedUpdate()
    {
        grounded = CheckGround();

        if (isFlying)
        {
            DoFlightMovement();
            DetectCircleRotation();
        }
        else
        {
            DoWalkMovement();
        }
    }

    // =====================================
    // ====== BASIC GROUND MOVEMENT ========
    // =====================================
    void DoWalkMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(h * walkSpeed, rb.velocity.y);
    }

    bool CheckGround()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 0.8f, LayerMask.GetMask("Ground"));
        return hit.collider != null;
    }

    void HandleJumpInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    // =====================================
    // ========== FLIGHT SYSTEM ============
    // =====================================
    void HandleFlightInput()
    {
        // Нажали пробел → включили РЕЖИМ ГОТОВНОСТИ
        if (Input.GetKeyDown(KeyCode.Space))
        {
            readyToFly = true;
        }

        bool rmb = Input.GetMouseButton(1);

        // Начало полёта
        if (readyToFly && rmb && mana > 0f && !isFlying)
            StartFlight();

        // Завершение полёта
        if ((!rmb || mana <= 0f) && isFlying)
            StopFlight();
    }

    void StartFlight()
    {
        isFlying = true;
        col.enabled = false;
        rb.gravityScale = 0f;
        rb.velocity = Vector2.zero;

        // для круговой атаки
        angleAccum = 0f;
        lastDir = Vector2.right;

        Debug.Log("FLIGHT STARTED");
    }

    void StopFlight()
    {
        isFlying = false;
        col.enabled = true;
        rb.gravityScale = 1f;
        readyToFly = false;

        // Если герой оказался внутри тайла → выдавить
        PushOutOfTile();

        Debug.Log("FLIGHT STOPPED");
    }

    void DoFlightMovement()
    {
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = (mouseWorld - (Vector2)transform.position).normalized;

        rb.velocity = dir * flightSpeed;
    }

    // =====================================
    // ========= MANA SYSTEM ===============
    // =====================================
    void HandleMana()
    {
        if (isFlying)
        {
            mana -= manaDrainPerSec * Time.deltaTime;
            if (mana < 0f) mana = 0f;
        }
        else
        {
            mana += manaRegenPerSec * Time.deltaTime;
            if (mana > manaMax) mana = manaMax;
        }
    }

    // =====================================
    // ======== CIRCLE ROTATION ============
    // =====================================
    void DetectCircleRotation()
    {
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = (mouseWorld - (Vector2)transform.position).normalized;

        // угол между прошлым направлением и новым
        float signed = Vector2.SignedAngle(lastDir, dir);

        angleAccum += signed;

        lastDir = dir;

        // два полных круга → 720°
        if (Mathf.Abs(angleAccum) >= 360f * fullRotationsNeeded)
        {
            angleAccum = 0f;
            AreaAttack();
        }
    }

    void AreaAttack()
    {
        Debug.Log("⚡ Атака по области!");

        // Тут можно вызывать врагов через интерфейс IEnemy
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 50f);
        foreach (var h in hits)
        {
            var enemy = h.GetComponent<EnemyConcept>();
            if (enemy)
                enemy.TakeHit();
        }

        // после удара — падаем
        StopFlight();
    }

    // =====================================
    // ======= PUSH OUT FROM TILE ==========
    // =====================================
    void PushOutOfTile()
    {
        for (int i = 0; i < 20; i++)
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, 0.2f, LayerMask.GetMask("Ground"));
            if (!hit) return;
            transform.position += Vector3.up * 0.1f;
        }
    }
}
