using UnityEngine;

public class EyeBlink : MonoBehaviour
{
    private Animator animator;
    private float blinkTimer;
    private float blinkInterval;

    void Start()
    {
        animator = GetComponent<Animator>();
        SetNewBlinkInterval();
    }

    void Update()
    {
        blinkTimer -= Time.deltaTime;

        if (blinkTimer <= 0)
        {
            EyesBlink();
            SetNewBlinkInterval();
        }
    }

    void EyesBlink()
    {
        StartCoroutine(BlinkCoroutine());
    }

    System.Collections.IEnumerator BlinkCoroutine()
    {
        animator.SetBool("IsBlinking", true);
        yield return new WaitForSeconds(0.1f); 
        animator.SetBool("IsBlinking", false);
    }

    void SetNewBlinkInterval()
    {
        blinkInterval = Random.Range(3f, 10f); 
        blinkTimer = blinkInterval;
    }
}