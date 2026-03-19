using UnityEngine;

public class MouthAnimation : MonoBehaviour
{
    private Animator animator;
    private PlayerController playerController;

    void Start()
    {
        animator = GetComponent<Animator>();
        playerController = GetComponentInParent<PlayerController>();
    }

    void Update()
    {
        // Update the Animator with the player's grounded state
        animator.SetBool("IsGrounded", playerController.IsGrounded());
    }
}