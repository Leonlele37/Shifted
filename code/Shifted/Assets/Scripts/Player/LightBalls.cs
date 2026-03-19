using System.Collections;
using UnityEngine;

public class LightBalls : MonoBehaviour
{
    private PlayerController playerController;
    private Rigidbody2D rb;
    private Collider2D triggerCollider;
    private ParticleSystem lightBallParticles;
    private SpriteRenderer spriteRenderer;

    // Start is called before the first frame update
    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
        lightBallParticles = GetComponentInChildren<ParticleSystem>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        triggerCollider = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Teleportable"))
        {
            // Call teleport method from PlayerController
            Debug.Log("Teleporting");
            playerController.Teleport(other.transform.position, true);
            StartCoroutine(DestroyAfterParticles());
        }
        else if (!other.gameObject.CompareTag("Player") && !other.gameObject.CompareTag("NotTeleportable"))
        {
            // Destroy this object if it touches anything other than Player
            StartCoroutine(DestroyAfterParticles());
        }
    }

    private IEnumerator DestroyAfterParticles()
    {
        // Disable the lightball's renderer and collider
        spriteRenderer.enabled = false;
        triggerCollider.enabled = false;
        rb.velocity = Vector2.zero; // Stop the lightball's movement
        lightBallParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        // Wait for the particle system to finish
        while (lightBallParticles.IsAlive(true))
        {
            yield return null;
        }

        // Destroy the lightball GameObject after particles finish
        Destroy(gameObject);
    }
}