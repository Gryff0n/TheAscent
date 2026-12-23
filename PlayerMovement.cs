using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

// A simple 2D movement controller for a player in Unity
public class PlayerMovement : MonoBehaviour
{

    private float playerInput = 0; // Horizontal input
    [SerializeField] private float speed = 250; // Horizontal speed

    // Jump properties
    [SerializeField] private float jumpForce = 7f;          // Force de saut initial
    [SerializeField] private float maxJumpTime = 0.35f;     // Durée max d’appui pour augmenter la hauteur
    [SerializeField] private float jumpHoldForce = 5f;      // Force appliquée pendant l’appui
    [SerializeField] private LayerMask groundLayer;         // Pour savoir si on touche le sol
    [SerializeField] private Transform groundCheck;         // Point de vérif au sol
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float airControlFactor = 0.5f;
    [SerializeField] private float snapDistance = 0.1f; // tolérance pour snapper
    [SerializeField] private float coyoteTime = 0.1f;     // Temps de tolérance après avoir quitté le sol
    [SerializeField] private float jumpBufferTime = 0.1f; // Temps pendant lequel un input saut est mis en mémoire
    [SerializeField] private Transform leftWallCheck;   // point de détection mur gauche
    [SerializeField] private Transform rightWallCheck;  // point de détection mur droit
    [SerializeField] private Vector2 wallCheckSize = new Vector2(0.1f, 0.9f); // largeur x hauteur du check
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.9f, 0.1f); // pour le sol (si tu veux remplacer aussi)
    [SerializeField] private float wallSnapDistance = 0.1f;

    [SerializeField] private FireflySpawner fireflySpawner;
    private Vector2 fireflyDirection = Vector2.zero;

    [Header("Pitch Shifting")]
    [SerializeField] private GameObject lightSFX;
    [Range(0.1f, 3f)] public float pitchMin = 0.9f;
    [Range(0.1f, 3f)] public float pitchMax = 1.1f;

    private bool isTouchingLeftWall;
    private bool isTouchingRightWall;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    public bool isGrounded;
    public bool isJumping;
    private float jumpTimeCounter;
    private Rigidbody2D rb;
    private AnimationHandler anim;
    private platform currentPlatform;

    private bool stopped = false;

    [Header("LightUp")]
    [SerializeField] private float lightUpCooldown = 2f;
    private float lastLightUpTime = -Mathf.Infinity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = gameObject.GetComponent<AnimationHandler>();
    }


    void Update()
    {
        if(!stopped)
        {
            playerInput = Input.GetAxisRaw("Horizontal");

            // Sol
            isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);

            // Murs gauche/droite
            isTouchingLeftWall = Physics2D.OverlapBox(leftWallCheck.position, wallCheckSize, 0f, groundLayer);
            isTouchingRightWall = Physics2D.OverlapBox(rightWallCheck.position, wallCheckSize, 0f, groundLayer);


            // ---- Gestion du coyote time
            if (isGrounded)
                coyoteTimeCounter = coyoteTime; // reset quand au sol
            else
                coyoteTimeCounter -= Time.deltaTime;

            // ---- Gestion du jump buffer
            if (Input.GetKeyDown(KeyCode.Space))
                jumpBufferCounter = jumpBufferTime;
            else
                jumpBufferCounter -= Time.deltaTime;

            HandleJump();
            ApplyBetterJump();
            SwapSprite();


            if (Input.GetKeyDown(KeyCode.Q) && SceneManager.GetActiveScene().name != "HellRoom" && Time.time - lastLightUpTime >= lightUpCooldown)
            {
                lastLightUpTime = Time.time;
                StartCoroutine(LightUp());
            }
        }
        
    }


    void ApplyBetterJump()
    {
        // Si le joueur tombe, on augmente la gravité
        if (!isJumping && !isGrounded)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
    }

    public void stop()
    {
        stopped = true;
        anim.stop();
        rb.velocity = Vector2.zero;
    }

    public void hurt()
    {
        stopped = true;
        anim.hurt();
        rb.velocity = Vector2.zero;
    }


    public void resume()
    {
        stopped = false;
        anim.resume();
    }


    void HandleJump()
    {
        // Début du saut avec Coyote Time + Jump Buffer
        if (jumpBufferCounter > 0 && coyoteTimeCounter > 0)
        {
            isJumping = true;
            jumpTimeCounter = 0;
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            // reset counters pour éviter un double saut instantané
            jumpBufferCounter = 0;
            coyoteTimeCounter = 0;
        }

        // Maintien du saut (comme avant)
        if (Input.GetKey(KeyCode.Space) && isJumping)
        {
            if (jumpTimeCounter < maxJumpTime)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce + jumpHoldForce);
                jumpTimeCounter += Time.deltaTime;
            }
        }

        if (Input.GetKeyUp(KeyCode.Space))
            isJumping = false;

        if (!isGrounded && rb.velocity.y <= 0)
            isJumping = false;
    }


    void SwapSprite()
    {
        if (playerInput > 0)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
        else if (playerInput < 0)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }
    }

    void FixedUpdate()
    {
        if(!stopped)
        {
            //si on est sur une plateforme mouvante, on bouge avec
            if (currentPlatform != null && isGrounded)
            {
                rb.position += (Vector2)currentPlatform.Delta;
            }


            float appliedSpeed = isGrounded ? speed : speed * airControlFactor;
            float targetVelocityX = playerInput * appliedSpeed * Time.fixedDeltaTime;

            // Bloquer le déplacement si on pousse contre un mur
            if ((isTouchingLeftWall && targetVelocityX < 0) || (isTouchingRightWall && targetVelocityX > 0))
            {
                targetVelocityX = 0;
            }

            rb.velocity = new Vector2(
                targetVelocityX,
                rb.velocity.y
            );

        }


    }
    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.TryGetComponent(out platform p))
        {
            foreach (ContactPoint2D contact in col.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    currentPlatform = p;
                    break;
                }
            }
        }
    }


    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.TryGetComponent(out platform platform))
            currentPlatform = null;
    }


    void LateUpdate()
    {
        bool snappedThisFrame = false;

        // ---- SNAP SOL (priorité)
        if (isGrounded && !snappedThisFrame)
        {
            RaycastHit2D hit = Physics2D.Raycast(
                groundCheck.position,
                Vector2.down,
                snapDistance,
                groundLayer
            );

            if (hit.collider != null)
            {
                float newY = hit.point.y + (transform.position.y - groundCheck.position.y);
                transform.position = new Vector3(transform.position.x, newY, transform.position.z);
                snappedThisFrame = true;
            }
        }

        // ---- SNAP MUR (SEULEMENT si pas de sol)
        if (!isGrounded && !snappedThisFrame)
        {
            if (isTouchingLeftWall)
            {
                RaycastHit2D hitwall = Physics2D.Raycast(
                    leftWallCheck.position,
                    Vector2.left,
                    wallSnapDistance,
                    groundLayer
                );

                if (hitwall.collider != null)
                {
                    float newX = hitwall.point.x + (transform.position.x - leftWallCheck.position.x);
                    transform.position = new Vector3(newX, transform.position.y, transform.position.z);
                }
            }
            else if (isTouchingRightWall)
            {
                RaycastHit2D hitwall = Physics2D.Raycast(
                    rightWallCheck.position,
                    Vector2.right,
                    wallSnapDistance,
                    groundLayer
                );

                if (hitwall.collider != null)
                {
                    float newX = hitwall.point.x + (transform.position.x - rightWallCheck.position.x);
                    transform.position = new Vector3(newX, transform.position.y, transform.position.z);
                }
            }
        }
    }

    private IEnumerator LightUp()
    {
        PlayLight();
        if (GetComponent<SpriteRenderer>().flipX)
            anim.LightupL();
        else
            anim.LightupR();
        yield return new WaitForSeconds(anim.WaitUntilEndOfAnimation());
    }



    // Appelé par CameraLook pour setter la direction
    public void SetFireflyDirection(Vector2 dir)
    {
        fireflyDirection = dir;
    }

    // Appelé par l'animation event
    public void ThrowFireflies()
    {
        fireflySpawner.SpawnFireflies(fireflyDirection);
    }



    public void PlayLight()
    {
        lightSFX.GetComponent<AudioSource>().pitch = Random.Range(pitchMin, pitchMax);
        Instantiate(lightSFX, gameObject.transform);
    }


    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
        }

        if (leftWallCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(leftWallCheck.position, wallCheckSize);
        }

        if (rightWallCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(rightWallCheck.position, wallCheckSize);
        }
    }

}
