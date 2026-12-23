using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    public float speed = 10f;
    public float jumpForce = 50f;

    private Rigidbody rb;
    private bool canMove = true;

    [Header("Managers Connection")]
    public ScoreManager scoreManager;
    public HealthManager healthManager;

    [Header("Audio")]
    public AudioClip collectSound;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!canMove) return;

        float moveInput = Input.GetAxis("Horizontal");

        // حركة يمين وشمال
        transform.Translate(new Vector3(moveInput * speed * Time.deltaTime, 0, 0));
    }

    private void OnTriggerEnter(Collider other)
    {
        // 🟦 المكعب الأزرق (سكور)
        if (other.CompareTag("BlueCube"))
        {
            if (scoreManager != null)
                scoreManager.AddScore(1);

            // صوت
            if (collectSound != null)
                AudioSource.PlayClipAtPoint(collectSound, transform.position);

            other.gameObject.SetActive(false);
        }

        // 🔴 الأحمر (ضرر)
        if (other.CompareTag("RedCylinder"))
        {
            if (healthManager != null)
                healthManager.TakeDamage(10);
        }

        // 🟪 البنفسجي (قفز)
        if (other.CompareTag("PurpleBar"))
        {
            // قفزة قوية
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }
    }

    public void StopMovement()
    {
        canMove = false;
        rb.linearVelocity = Vector3.zero;
    }
}