using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lever : MonoBehaviour
{
    
    public Material activatedMaterial;
    private Renderer objectRenderer;
    
    

    private void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("LightBall") )
        {
            Activate();
        }
    }

    private void Activate()
    {
        objectRenderer.material = activatedMaterial;
        DoorManager.Instance.SetDoorState(true);
    }
    
}