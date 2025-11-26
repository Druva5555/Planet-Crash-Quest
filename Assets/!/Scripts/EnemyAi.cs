using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement & Combat")]
    public float explosionDistance = 1.5f;
    public float moveSpeed = 3.5f;
    public float damage = 20f;
    public float explosionForce = 5f;
    public float enemyHealth = 10f;

    [Header("FX & Prefabs")]
    public GameObject explosionEffect;
    public GameObject fuelCan;
    public AudioClip explosionSound;

    private NavMeshAgent agent;
    private bool exploded = false;

    // Use this as the explosion radius (keeps values clear)
    private float explosionRadius => explosionDistance * 2f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
            agent.speed = moveSpeed;
    }

    void Update()
    {
        if (!PlayerTarget.Instance || exploded) return;

        if (agent != null && PlayerTarget.Instance != null)
            agent.SetDestination(PlayerTarget.Instance.position);

        // Only call Explode(shouldDamagePlayer: true) if enemy is close enough to the player.
        if (PlayerTarget.Instance != null &&
            Vector3.Distance(transform.position, PlayerTarget.Instance.position) <= explosionDistance)
        {
            Explode(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (exploded) return;

        if (other.CompareTag("Bullet"))
        {
            float damageDealt = 2f;
            if (other.TryGetComponent<BulletDamage>(out var bullet))
                damageDealt = bullet.damageAmount;

            enemyHealth -= damageDealt;

            // Optionally destroy the bullet
            // Destroy(other.gameObject);

            if (enemyHealth <= 0f)
            {
                // Enemy died from bullet — do NOT damage player by default
                Explode(false);
            }
        }
    }

    /// <summary>
    /// Explode the enemy.
    /// If shouldDamagePlayer is true, attempt to apply damage to the player.
    /// </summary>
    /// <param name="shouldDamagePlayer"></param>
    void Explode(bool shouldDamagePlayer)
    {
        if (exploded) return;
        exploded = true;

        if (agent != null)
            agent.isStopped = true;

        // Damage player only when explosion is intended to hurt the player
        if (shouldDamagePlayer && PlayerTarget.Instance != null)
        {
            var player = PlayerTarget.Instance.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }

        // Spawn visual effect at this exact position
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        // Always spawn fuel can at the same position when enemy dies
        if (fuelCan != null)
            Instantiate(fuelCan, transform.position, Quaternion.identity);

        // Play sound once
        if (explosionSound != null)
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);

        // Apply physics explosion force to nearby rigidbodies
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (var hit in colliders)
        {
            Rigidbody rb = hit.attachedRigidbody;
            if (rb)
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
        }

        Debug.Log($"Enemy exploded. Damage to player applied: {shouldDamagePlayer}. DamageValue: {damage}");

        // Destroy enemy gameobject
        Destroy(gameObject);
    }

    // Optional visualisation in the editor to see explosion radius
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
