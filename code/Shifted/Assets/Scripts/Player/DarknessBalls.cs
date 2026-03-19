using Unity.VisualScripting;
using UnityEngine;

public class DarknessBalls : MonoBehaviour
{
    private PlayerController playerController;
    private void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
       
         if (other.CompareTag("Player"))
         {
             return;
         }
         else
         {
             playerController.canTeleportBall = false;
             Destroy(gameObject);
         }
         if (other.CompareTag("NotTeleportable"))
         {
             return;
         }
    }
    

    public class DarknessProjectile : MonoBehaviour
    {
        void OnDestroy()
        {
            PlayerController playerController = FindObjectOfType<PlayerController>();
            if (playerController != null)
            {
                playerController.DestroyDarknessBall();
            }
        }
    }

    
}