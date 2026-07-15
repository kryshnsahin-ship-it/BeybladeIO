using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;

    [Header("Viraj (derece/saniye) - düşük değer geniş/gerçekçi bir dönüş yayı oluşturur")]
    public float turnSpeed = 200f;

    [Header("Duvara Çarpma Hız Kaybı")]
    public float speedRecoverRate = 1.5f;

    [Header("Bot Kontrolü")]
    public bool isBotControlled = false;
    [HideInInspector] public Vector2 botInput;

    private float speedPenalty = 1f;
    private float steeringLockTimer = 0f;
    private float boostMultiplier = 1f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (steeringLockTimer > 0f)
        {
            steeringLockTimer -= Time.deltaTime;
        }
        else
        {
            Vector2 input = isBotControlled
                ? botInput
                : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

            if (input.sqrMagnitude > 0.05f)
            {
                float targetAngle = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg - 90f;
                Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }
        }

        speedPenalty = Mathf.Min(1f, speedPenalty + speedRecoverRate * Time.deltaTime);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = transform.up * moveSpeed * speedPenalty * boostMultiplier;
    }

    public void ApplySpeedPenalty(float multiplier)
    {
        speedPenalty = multiplier;
    }

    public void LockSteering(float duration)
    {
        steeringLockTimer = duration;
    }

    public void SetBoostMultiplier(float multiplier)
    {
        boostMultiplier = multiplier;
    }
}