using UnityEngine;
using UnityEngine.Rendering;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float gravity = -9.81f * 2f;
    [SerializeField] public int maxHealth = 30;
    [SerializeField] private float yRotationCorrection = -49.361f;
    [SerializeField] FloatingHealthBar healthBar;

    public bool isDead;

    public int currentHealth;
    private Transform target;
    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;

    private bool isAtPoint;

    private void Start()
    {
        currentHealth = maxHealth;

        healthBar = GetComponentInChildren<FloatingHealthBar>(true);
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        GameObject targetObj = GameObject.FindGameObjectWithTag("Point");
        if (targetObj != null)
            target = targetObj.transform;
    }

    private void Update()
    {
      

        if (isDead || target == null)
            return;

        
        if (!isAtPoint)
        {
            Vector3 direction = target.position - transform.position;
            direction.y = 0f;
            direction.Normalize();

            controller.Move(direction * speed * Time.deltaTime);

            // Gravity
            if (controller.isGrounded && velocity.y < 0)
                velocity.y = -2f;

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);

            // Rotation
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                lookRotation *= Quaternion.Euler(0f, yRotationCorrection, 0f);
                transform.rotation = lookRotation;
            }
        }

        
        animator.SetBool("IsStopped", isAtPoint);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Point"))
        {
            isAtPoint = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Point"))
        {
            isAtPoint = false;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        healthBar.UpdateHealthBar(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        animator.SetBool("IsDead", true);

        enabled = false;

        Destroy(gameObject, 1.15f);
    }
}