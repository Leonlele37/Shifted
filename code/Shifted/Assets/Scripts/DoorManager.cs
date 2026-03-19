using UnityEngine;

public class DoorManager : MonoBehaviour
{
    public static DoorManager Instance { get; private set; }
    private bool isDoorPassable = false;
    public Material activatedMaterial;
    private Renderer objectRenderer;
    private Collider2D doorCollider;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        
        objectRenderer = GetComponent<Renderer>();
        

        
        doorCollider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        
    }

    public void SetDoorState(bool state)
    {
        isDoorPassable = state;
        ChangeColor(); 
        doorCollider.enabled = !isDoorPassable; 
    }

    private void ChangeColor()
    {
        if (objectRenderer == null)
        {
            Debug.LogWarning("Renderer component is not assigned in DoorManager.");
            return;
        }

        if (isDoorPassable)
        {
            objectRenderer.material = activatedMaterial;
        }
        else
        {
            
        }
    }

   
}