//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class BulletDamage : MonoBehaviour
//{
//    public float damageAmount = 2f;
//}



using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDamage : MonoBehaviour
{
    public float damageAmount = 2f; // We aren't using this, but it's fine to leave it.

    // --- NEW FUNCTION ---
    // This function runs automatically when this trigger-collider hits another collider.
    void OnTriggerEnter(Collider other)
    {
        // Check if the object we hit is tagged as "Asteroid"
        if (other.CompareTag("Asteroid"))
        {
            // Get the Asteroid component from the object we hit
            Asteroid asteroid = other.GetComponent<Asteroid>();

            // If the script exists, call its HitByBullet function
            if (asteroid != null)
            {
                asteroid.HitByBullet();
            }
            else
            {
                // Fallback: If it's tagged but has no script, just destroy it
                Destroy(other.gameObject);
            }

            // Destroy the bullet itself on impact
            Destroy(gameObject);
        }
    }
}