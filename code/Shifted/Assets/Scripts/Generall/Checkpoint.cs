using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Material activeMaterial;
    private SpriteRenderer spriteRenderer;
    public ParticleSystem checkpointParticles;
    private Collider2D checkpointCollider;
    [SerializeField] private AudioSource hoversound;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.UpdateSpawn(transform);
            spriteRenderer.material = activeMaterial;
            if (checkpointParticles != null)
            {
                checkpointParticles.Play();
            }
            hoversound.Play();
            checkpointCollider.enabled = false;
        }
    }
    void Start()
    {
        checkpointCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

   
}
