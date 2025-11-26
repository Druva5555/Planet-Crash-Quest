//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class Asteroid : MonoBehaviour
//{
//    public float speed = 5f;
//    private Vector3 moveDirection;

//    public void Initialize(Vector3 targetPosition)
//    {
//        // Get direction toward player at spawn time
//        moveDirection = (targetPosition - transform.position).normalized;
//    }

//    void Update()
//    {
//        // Move in that direction
//        transform.position += moveDirection * speed * Time.deltaTime;
//    }
//}




using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float speed = 5f;
    public GameObject explosionEffect;

    public float lifespan = 20f;

    private Vector3 moveDirection;

    void Start()
    {
        Destroy(gameObject, lifespan);
    }

    public void Initialize(Vector3 targetPosition)
    {
        moveDirection = (targetPosition - transform.position).normalized;
    }

    void Update()
    {
        transform.position += moveDirection * speed * Time.deltaTime;
    }

    public void HitByBullet()
    {
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        SpaceShipController spaceship = FindObjectOfType<SpaceShipController>();
        if (spaceship != null)
        {
            spaceship.IncreaseTargetCount();
        }
        else
        {
            Debug.LogWarning("No SpaceShipController found in the scene!");
        }


        Destroy(gameObject);
    }


}



//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class Asteroid : MonoBehaviour
//{
//    public float speed = 5f;
//    private Vector3 moveDirection;

//    // Assign a particle effect prefab in the Inspector for the explosion
//    public GameObject explosionEffect;

//    public void Initialize(Vector3 targetPosition)
//    {
//        // Get direction toward player at spawn time
//        moveDirection = (targetPosition - transform.position).normalized;
//    }

//    void Update()
//    {
//        // Move in that direction
//        transform.position += moveDirection * speed * Time.deltaTime;
//    }

//    // --- SIMPLIFIED PUBLIC METHOD ---
//    // This is called by the Bullet.cs script when this asteroid is hit
//    public void HitByBullet()
//    {
//        // 1. Spawn the explosion effect (if one is assigned)
//        if (explosionEffect != null)
//        {
//            Instantiate(explosionEffect, transform.position, Quaternion.identity);
//        }

//        // 2. Destroy the asteroid itself (no health check)
//        Destroy(gameObject);
//    }
//}