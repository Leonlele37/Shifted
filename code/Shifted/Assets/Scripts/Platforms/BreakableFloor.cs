using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakableFloor : MonoBehaviour
{
    [SerializeField] SpriteRenderer platformRenderer;
    [SerializeField] BoxCollider2D platformCollider;
    
    

    void Start()
    {
        platformRenderer = GetComponent<SpriteRenderer>();
        platformCollider = GetComponent<BoxCollider2D>();
        
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Vector3 normal = other.GetContact(0).normal;
            Debug.Log(normal);
            if (normal.y < 0f)
            {
                StartCoroutine(Break());
            }
            
        }
    }
    IEnumerator Break ()
    {
        yield return new WaitForSeconds(0.7f);
        platformRenderer.enabled = false;
        platformCollider.enabled = false;
        yield return new WaitForSeconds(2.5f);
        platformRenderer.enabled = true;
        platformCollider.enabled = true;
    }
}

