using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerOneManager : MonoBehaviour
{
    // Movement Things
    float horizontalInput;
    public Vector3 rightOffset = new Vector3(1f, 0f, 0f); 
    public Vector3 leftOffset = new Vector3(-1f, 0f, 0f); 
    public bool isFacingRight = true;
    bool isJumping = false;
    public bool canMove = true;
    Rigidbody2D rb;
    public float backmult = 0.8f;
    public Transform p1tf;
    public Transform p2tf;
    // Attack Things
    public int P1AttackType = 1;
    public bool P1IsAttacking = false;
    public bool P1CanAttack = true;
    public bool P1WasHit = false;
    public bool isBlocking = false;
    public bool canBlock = true;
    public GameObject P1Hitbox;
    public PlayerOneStats playerStats;
    public Transform HitboxPointRight;
    public Transform HitboxPointLeft;
    private Coroutine attackCoroutine;
    public PlayerTwoStats player2Stats;
    // Block Effect Things
    public SpriteRenderer playerSpriteR;
    private Color originalColor;
    public Color blockColor = Color.blue; 
    public float effectDuration = 1f;
    public float fadeOutDuration = 0.5f;
    private Coroutine blockCo;
    public int latCtr = 0;
    private Coroutine latReset;

    // Animation Things
    public Animator playerAnim;

    // Sound Things
    public AudioSource lightAttackSound;
    public AudioSource heavyAttackSound;
    public AudioSource light1;
    public AudioSource light2;
    public AudioSource light3;
    public AudioSource block;
    public AudioSource jump;
    void Start()
    {
        // Movement
        rb = GetComponent<Rigidbody2D>();
        // Attacks
        P1Hitbox.SetActive(false);
        UpdateHitboxPosition();
        originalColor = playerSpriteR.material.color;
        // Sound
        if (playerStats.id == 1)
        {
            lightAttackSound.resource = light1.resource;
        }
        else if (playerStats.id == 2)
        {
            lightAttackSound.resource = light2.resource;
        }
        else if (playerStats.id == 3)
        {
            lightAttackSound.resource = light3.resource;
        }
        else
        {
            lightAttackSound.resource = light1.resource;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Movement
        horizontalInput = Input.GetAxis("P1Horizontal");

        FlipSprite();

        if (Input.GetButtonDown("P1Jump") && !isJumping && canMove)
        {
            rb.velocity = new Vector2(rb.velocity.x, playerStats.jump);
            jump.Play();
            isJumping = true;
            playerAnim.SetBool("isJumping", true);
        }

        if (!canMove)
        {
            rb.gravityScale = 0;
        }
        else
        {
            rb.gravityScale = 2;
        }

        HitboxPointRight.position = transform.position + rightOffset;
        HitboxPointLeft.position = transform.position + leftOffset;

        // Fighting Ifs
        if (Input.GetKeyDown(KeyCode.F) && !P1IsAttacking && P1CanAttack)
        {
            StartCoroutine(P1LightAttack());
            P1IsAttacking = true;
            P1AttackType = 1;
        }
        if (Input.GetKeyDown(KeyCode.G) && !P1IsAttacking && P1CanAttack)
        {
            StartCoroutine(P1HeavyAttack());
            P1IsAttacking = true;
            P1AttackType = 2;
        }
        if (Input.GetKeyDown(KeyCode.E) && canBlock)
        {
            isBlocking = true;
            canMove = false;
            P1CanAttack = false;
            playerAnim.SetBool("isBlocking", true);
        }
        if (Input.GetKeyUp(KeyCode.E) && isBlocking)
        {
            isBlocking = false;
            canMove = true;
            P1CanAttack = true;
            playerAnim.SetBool("isBlocking", false);
        }
        // Anim
        playerAnim.SetInteger("id", playerStats.id);
    }

    private void FixedUpdate()
    {
        // Movement
        if (canMove)
        {
            if (horizontalInput != 0)
            {
                if (horizontalInput < 0 && isFacingRight || horizontalInput > 0 && !isFacingRight)
                {
                    rb.velocity = new Vector2(horizontalInput * playerStats.speed * backmult, rb.velocity.y);
                    playerAnim.SetBool("isWalkingBack", true);
                    playerAnim.SetBool("isWalking", false);
                }
                else
                {
                    rb.velocity = new Vector2(horizontalInput * playerStats.speed, rb.velocity.y);
                    playerAnim.SetBool("isWalking", true);
                    playerAnim.SetBool("isWalkingBack", false);
                }
            }
            else
            {
                rb.velocity = new Vector2(0, rb.velocity.y);
                playerAnim.SetBool("isWalking", false);
                playerAnim.SetBool("isWalkingBack", false);
            }
        }
    }

    // Movement Functions
    void FlipSprite()
    {
        if (isFacingRight && canMove && p1tf.position.x > p2tf.position.x || !isFacingRight && canMove && p2tf.position.x > p1tf.position.x)
        {
            isFacingRight = !isFacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
            UpdateHitboxPosition();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        isJumping = false;
        playerAnim.SetBool("isJumping", false);
    }

    // Attack Functions
    public IEnumerator P1LightAttack()
    {
        UpdateHitboxPosition();
        canMove = false;
        canBlock = false;
        P1Hitbox.SetActive(true);
        playerAnim.SetBool("isLightAttacking", true);
        yield return new WaitForSeconds(playerStats.attackSpeed);
        P1Hitbox.SetActive(false);
        P1IsAttacking = false;
        canMove = true;
        canBlock = true;
        playerAnim.SetBool("isLightAttacking", false);
        yield break;
    }

    public IEnumerator P1HeavyAttack()
    {
        UpdateHitboxPosition();
        playerAnim.SetBool("isHeavyCharging", true);
        canMove = false;
        canBlock = false;
        yield return new WaitForSeconds(playerStats.heavySpeed);
        playerAnim.SetBool("isHeavyCharging", false);
        if (!P1WasHit)
        {
            P1Hitbox.SetActive(true);
            playerAnim.SetBool("isHeavyAttacking", true);
            yield return new WaitForSeconds(playerStats.attackSpeed);
        }
        playerAnim.SetBool("isHeavyAttacking", false);
        P1Hitbox.SetActive(false);
        P1IsAttacking = false;
        canMove = true;
        canBlock = true;
        yield break;
    }

    public void TakeDamage(float damage, int latCtr, int attackType)
    {
        if (isBlocking || latCtr >= player2Stats.canHitAmount)
        {
            playerStats.health -= damage * playerStats.blockScore;
            if (blockCo != null)
            {
                StopCoroutine(blockCo);
            }
            blockCo = StartCoroutine(BlockEffect());
        }
        else
        {
            playerAnim.SetBool("isHit", true);
            playerAnim.SetInteger("hitType", attackType);
            playerStats.health -= damage;
            P1CanAttack = false;
            P1WasHit = true;
            canMove = false;
            canBlock = false;
            if (attackCoroutine != null)
            {
                StopCoroutine(attackCoroutine);
            }
            attackCoroutine = StartCoroutine(P1AttackCapable());
        }    
    }

    public IEnumerator P1AttackCapable()
    {
        yield return new WaitForSeconds(1);
        P1WasHit = false;
        P1CanAttack = true;
        canMove = true;
        canBlock = true;
        attackCoroutine = null;
        playerAnim.SetBool("isHit", false);
        playerAnim.SetInteger("hitType", 0);
        yield break;
    }

    // Block Functions

    public IEnumerator BlockEffect()
    {
        block.Play();
        playerSpriteR.material.color = blockColor;
        yield return new WaitForSeconds(effectDuration);
        float timer = 0f;
        while (timer < fadeOutDuration)
        {
            timer += Time.deltaTime;
            playerSpriteR.material.color = Color.Lerp(blockColor, originalColor, timer / fadeOutDuration);
            yield return null;
        }
        playerSpriteR.material.color = originalColor;
    }

    public void StartReset()
    {
        if (latReset != null)
        {
            StopCoroutine(latReset);
        }
        latReset = StartCoroutine(LatResets());
    }
    public IEnumerator LatResets()
    {
        yield return new WaitForSeconds(3);
        latCtr = 0;
        yield break;
    }
    
    void UpdateHitboxPosition()
    {
        if (isFacingRight && !P1IsAttacking)
        {
            P1Hitbox.transform.position = HitboxPointRight.position;
            P1Hitbox.transform.rotation = HitboxPointRight.rotation;
        }
        else if (!isFacingRight && !P1IsAttacking)
        {
            P1Hitbox.transform.position = HitboxPointLeft.position;
            P1Hitbox.transform.rotation = HitboxPointLeft.rotation;
        }
    }
}
