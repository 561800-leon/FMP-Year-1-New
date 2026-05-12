using UnityEngine;

public class Bullet : MonoBehaviour
{
    private int damage = 12;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            EnemyMovement enemy =
                    collision.gameObject.GetComponentInParent<EnemyMovement>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}