using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using ColorUtility = UnityEngine.ColorUtility;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    public float jumpHeight;
    private float horizontalDirection;
    private bool facingRight = true;
    private bool grounded;
    private Rigidbody2D rb;
    private Vector2 moveDirection;

    [Header("Ground Check")]
    private float coyoteTime = 0.15f;
    private float coyoteTimeCounter;

    [Header("Health")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Dashing")]
    [SerializeField] private float dashingVelocity;
    [SerializeField] private float dashingTime;
    [SerializeField] private float dashingCooldown;
    private bool isDashing;
    private bool canDash = true;
    public TrailRenderer trailRenderer;
    private Vector2 dashingDirection;

    [Header("Blink")]
    public float blinkDistance;
    public float blinkCooldown;
    private bool canBlink = true;

    [Header("Light Projectile")]
    public GameObject lightProjectile;
    public float lightBallCooldown;
    public float speedLightBall;
    private bool canShootLightBall = true;

    [Header("Darkness Projectile")]
    public GameObject darknessProjectile;
    private GameObject currentDarknessBall;
    public float darknessBallCooldown;
    public float speedDarknessBall;
    private bool canShootDarknessBall = true;
    public bool canTeleportBall = false;

    [Header("Color Change")]
    public float colorChangeCooldown;
    public bool canChangeColor = true;
    private bool colorChanged = false;
    public bool darkness = false;

    [Header("Particles")]
    public ParticleSystem footstepParticles;
    public ParticleSystem teleportParticleSystem;
    public ParticleSystem teleportBehindParticleSystem;
    private Transform footstepParticlesTransform;

    [Header("UI")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private TextMeshProUGUI darknessBallCooldownText;

    [Header("Other")]
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private float originalGravity;
    private AudioSource deathAudioSource;
    private AudioSource dashAudioSource;
    private AudioSource jumpAudioSource;
    private AudioSource teleportAudioSource;
    public float maxFallingSpeed = 23f;

    public static bool doublejump = false;
    public static bool isBeingHooked = false;

    void Start()
    {
        InitializeComponents();
    }

    void Update()
    {
        if (PauseMenu.isPaused)
        {
            HandlePause();
            return;
        }

        HandleInput();
        HandleMovement();
        HandleJumping();
        HandleDashing();
        HandleBlinking();
        HandleLightShooting();
        HandleDarknessShooting();
        HandleColorChange();
        HandlePause();
    }

    private void InitializeComponents()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        currentHealth = maxHealth;
        originalGravity = rb.gravityScale;

        if (footstepParticles == null)
        {
            footstepParticles = GetComponentInChildren<ParticleSystem>();
        }

        footstepParticlesTransform = footstepParticles.transform;

        AudioSource[] audioSources = GetComponents<AudioSource>();
        deathAudioSource = audioSources[0];
        dashAudioSource = audioSources[1];
        jumpAudioSource = audioSources[2];
        teleportAudioSource = audioSources[3];
    }

    private void HandleInput()
    {
        horizontalDirection = Input.GetAxisRaw("Horizontal");
    }

    private void HandleMovement()
    {
        if (!isDashing && !isBeingHooked)
        {
            rb.velocity = new Vector2(horizontalDirection * moveSpeed, Mathf.Clamp(rb.velocity.y, -maxFallingSpeed, maxFallingSpeed));
            FlipCharacter();

            if (Mathf.Abs(horizontalDirection) > 0.1f && grounded)
            {
                if (!footstepParticles.isPlaying)
                {
                    footstepParticles.Play();
                }
            }
            else
            {
                if (footstepParticles.isPlaying)
                {
                    footstepParticles.Stop();
                }
            }
        }
    }

    private void HandleJumping()
    {
        if (grounded)
        {
            doublejump = true;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (Input.GetButtonDown("Jump") && (coyoteTimeCounter > 0f))
        {
            Jump();
        }

        if (Input.GetButtonDown("Jump") && doublejump && !grounded && (coyoteTimeCounter < 0f))
        {
            PerformDoubleJump();
        }
    }

    private void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
        jumpAudioSource.Play();
        coyoteTimeCounter = 0f;
    }

    private void PerformDoubleJump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
        jumpAudioSource.Play();
        doublejump = false;
    }

    private void HandleDashing()
    {
        if (Input.GetButtonDown("Dash") && canDash && !darkness)
        {
            StartCoroutine(Dash());
        }
    }

    IEnumerator Dash()
    {
        isDashing = true;
        canDash = false;
        dashAudioSource.Play();

        rb.gravityScale = 0;
        dashingDirection = new Vector2(horizontalDirection, 0);
        if (dashingDirection == Vector2.zero)
        {
            dashingDirection = new Vector2(transform.localScale.x, 0);
        }

        trailRenderer.emitting = true;
        rb.velocity = dashingDirection.normalized * dashingVelocity;
        yield return new WaitForSeconds(dashingTime);
        rb.velocity = Vector2.zero;
        rb.gravityScale = originalGravity;
        isDashing = false;
        trailRenderer.emitting = false;
        yield return new WaitForSeconds(dashingCooldown);
        canDash = true;
    }

    private void HandleBlinking()
    {
        if (Input.GetButtonDown("Dash") && canBlink && darkness)
        {
            StartCoroutine(Blink());
        }
    }

    IEnumerator Blink()
    {
        canBlink = false;
        teleportAudioSource.Play();

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(transform.position, blinkDistance, LayerMask.GetMask("Enemy"));
        if (enemiesInRange.Length > 0)
        {
            Collider2D closestEnemy = GetClosestEnemyToMouse(enemiesInRange, mousePosition);
            if (closestEnemy != null)
            {
                TeleportBehindEnemy(closestEnemy.transform.position);
            }
        }

        yield return new WaitForSeconds(blinkCooldown);
        canBlink = true;
    }

    private Collider2D GetClosestEnemyToMouse(Collider2D[] enemies, Vector3 mousePosition)
    {
        Collider2D closestEnemy = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D enemy in enemies)
        {
            float distance = Vector3.Distance(enemy.transform.position, mousePosition);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }

    private void TeleportBehindEnemy(Vector3 enemyPosition)
    {
        Vector3 direction = enemyPosition - transform.position;
        coyoteTimeCounter = 0f;
        transform.position = enemyPosition + direction.normalized * 1f;
        rb.velocity = Vector2.zero;

        if (teleportBehindParticleSystem != null)
        {
            ParticleSystem particles = Instantiate(teleportBehindParticleSystem, transform.position, Quaternion.identity);
            particles.Play();
            Destroy(particles.gameObject, particles.main.duration);
        }
        doublejump = true;
    }

    private void HandleLightShooting()
    {
        if (Input.GetMouseButtonDown(0) && !darkness && canShootLightBall)
        {
            StartCoroutine(LightBall());
        }
    }

    IEnumerator LightBall()
    {
        canShootLightBall = false;
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;
        Vector3 direction = (mousePosition - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        GameObject lightBall = Instantiate(lightProjectile, transform.position, rotation);
        Rigidbody2D lightBallRB = lightBall.GetComponent<Rigidbody2D>();
        lightBallRB.velocity = direction * speedLightBall;
        yield return new WaitForSeconds(lightBallCooldown);
        canShootLightBall = true;
    }

    private void HandleDarknessShooting()
    {
        if (Input.GetMouseButtonDown(0) && darkness && canShootDarknessBall && !canTeleportBall)
        {
            StartCoroutine(DarknessBall());
        }
        else if (Input.GetMouseButtonDown(0) && darkness && canTeleportBall && currentDarknessBall != null)
        {
            Vector2 position = currentDarknessBall.transform.position;
            Teleport(position, false);
            canTeleportBall = false;
            Destroy(currentDarknessBall);
        }
    }

    IEnumerator DarknessBall()
    {
        StartCoroutine(DarknessBallCooldown());
        canShootDarknessBall = false;
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;
        Vector3 direction = (mousePosition - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        currentDarknessBall = Instantiate(darknessProjectile, transform.position, rotation);
        Rigidbody2D darknessBallRB = currentDarknessBall.GetComponent<Rigidbody2D>();
        darknessBallRB.velocity = direction * speedDarknessBall;
        

        yield return new WaitForSeconds(0.2f);
        if (currentDarknessBall != null)
        {
            canTeleportBall = true;
        }
        
    }
    public void DestroyDarknessBall()
    {
        if (currentDarknessBall != null)
        {
            Destroy(currentDarknessBall);
            currentDarknessBall = null;
            canTeleportBall = false;
            canShootDarknessBall = true;
        }
    }

    IEnumerator DarknessBallCooldown()
    {
        float remainingCooldown = darknessBallCooldown;
        while (remainingCooldown > 0f)
        {
            remainingCooldown -= Time.deltaTime;
            darknessBallCooldownText.text = remainingCooldown.ToString("f1");
            yield return null;
        }
        canShootDarknessBall = true;
    }

    private void HandleColorChange()
    {
        if (Input.GetMouseButtonDown(1))
        {
            ChangeColor();
        }
    }

    public void ChangeColor()
    {
        if (!canChangeColor) return;

        Color newColor;
        if (ColorUtility.TryParseHtmlString("#00ADB5", out newColor))
        {
            if (colorChanged)
            {
                spriteRenderer.color = originalColor;
                darkness = false;
                canChangeColor = false;
                StartCoroutine(StartColorChangeCooldown());
            }
            else
            {
                originalColor = spriteRenderer.color;
                spriteRenderer.color = newColor;
                darkness = true;
                StartCoroutine(StartColorChangeCooldown());
            }
            colorChanged = !colorChanged;
        }
        
    }

    IEnumerator StartColorChangeCooldown()
    {
        yield return new WaitForSeconds(colorChangeCooldown);
        canChangeColor = true;
    }

    

    private void HandlePause()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pauseMenu.SetActive(!pauseMenu.activeSelf);
        }
    }

    private void FlipCharacter()
    {
        if (facingRight && horizontalDirection < 0)
        {
            Flip();
        }
        else if (!facingRight && horizontalDirection > 0)
        {
            Flip();
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;

        Vector3 particleScale = footstepParticlesTransform.localScale;
        particleScale.x *= -1;
        footstepParticlesTransform.localScale = particleScale;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            HandleDeath();
        }
    }

    private void HandleDeath()
    {
        deathAudioSource.Play();
        transform.position = GameManager.Instance.respawnPoint.position;
        Destroy(currentDarknessBall);
        GameObject[] lightBalls = GameObject.FindGameObjectsWithTag("LightBall");

        foreach (GameObject lightBall in lightBalls)
        {
            Destroy(lightBall);
        }
    }

    public void Teleport(Vector2 position, bool lightBallPort)
    {
        transform.position = position;
        teleportAudioSource.Play();
        coyoteTimeCounter = 0f;
        rb.velocity = Vector2.zero;
        doublejump = true;
        StartCoroutine(StopGravity());
        
        ParticleSystem particles = Instantiate(lightBallPort ? teleportParticleSystem : teleportBehindParticleSystem, transform.position, Quaternion.identity);
        if (particles != null)
        {
            particles.Play();
            Destroy(particles.gameObject, particles.main.duration);
        }
    }

    IEnumerator StopGravity()
    {
        rb.gravityScale = 0f;
        yield return new WaitForSeconds(0.15f);
        rb.gravityScale = originalGravity;
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            Vector3 normal = other.GetContact(0).normal;
            if (normal.y > 0.95f)
            {
                grounded = true;
                coyoteTimeCounter = coyoteTime;
                doublejump = true;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            grounded = false;
            if (footstepParticles.isPlaying)
            {
                footstepParticles.Stop();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Teleportable"))
        {
            
            other.tag = "NotTeleportable";
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("NotTeleportable"))
        {
            
            other.tag = "Teleportable";
        }
    }

    public bool IsGrounded()
    {
        return grounded;
    }
}
