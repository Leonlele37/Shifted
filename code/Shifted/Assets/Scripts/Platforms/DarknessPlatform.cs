using UnityEngine;

public class DarknessPlatform : MonoBehaviour
{
    private bool darkness;
    private PlayerController playerController;
    private Collider2D platformCollider;
    private GameObject player;
    private Collider2D playerCollider;
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerController = player.GetComponent<PlayerController>();
            playerCollider = player.GetComponent<Collider2D>();
        }
        platformCollider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        darkness = playerController.darkness;
        if (darkness)
        {
            Physics2D.IgnoreCollision(playerCollider, platformCollider, true);

        }
        else
        {
            Physics2D.IgnoreCollision(playerCollider, platformCollider, false);
        }
    }

    
}