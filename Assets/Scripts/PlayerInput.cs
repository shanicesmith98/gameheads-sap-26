using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;


public class PlayerInput : MonoBehaviour
{
    private float moveInput;

    [Header("------------Player Movement Control------------")]
    public float Speed = 5f;
    public float jumpHeight = 5f;
    [Header("------------Abilities------------")]
    public bool isCrouching = false;

    public bool ZeroGravity = false;
    public float addedJump;
    public bool runFaster = false;
    public float addedSpeed = 1.5f;

    public LayerMask Ground;

    [Header("------------Fear Meter------------")]
    public float FearMeter_DepletionRate = 5f;
    public float FearMeter_HealingRate = 5f;
    public bool PauseMeter = false;

    [Header("------------coding stuff idk------------")]
    public bool canMove = true;
    public bool Spawn = false;
    public bool LevelComplete;
    public bool PlayCutscene = false;

    //private bool isGrounded;
    private bool touchingLight;
    private bool speedBoost = false;
    private BoxCollider2D coll;

    PlayerFear PF;
    GameManager GM;
    ManagerScene MS;
    SpriteRenderer SP;
    Rigidbody2D rb;
    Animator anim;
    AudioPlayer AP;
    AudioManager AM;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PF = FindFirstObjectByType<PlayerFear>();
        GM = FindFirstObjectByType<GameManager>();
        MS = FindFirstObjectByType<ManagerScene>();
        AP = FindFirstObjectByType<AudioPlayer>();
        AM = FindFirstObjectByType<AudioManager>();



        rb = GetComponent<Rigidbody2D>();
        SP = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        coll = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(PF.DarkLevel)
        {
            if(!PauseMeter)
            {
                if(touchingLight)
                {
                PF.TakeDamage(-FearMeter_HealingRate * Time.deltaTime);
                }
                else
                {
                PF.TakeDamage(FearMeter_DepletionRate * Time.deltaTime);
                }
            }
        }

  
    }

    private IEnumerator Cooldown(float time)
    {
        speedBoost = true;
        yield return new WaitForSeconds(time);
        speedBoost = false;
    }

    private void FixedUpdate()
    {
        if(!GM.isGameOver && canMove)
        {
            if(speedBoost)
            {
            Debug.Log("SPEED BOOST!");
            rb.linearVelocity = new Vector2(moveInput * (Speed * 2f), rb.linearVelocityY);
            }
            else if(isCrouching)
            {
                rb.linearVelocity = new Vector2(moveInput * (Speed*0.5f), rb.linearVelocityY);
            }
            else if(runFaster)
            {
            rb.linearVelocity = new Vector2(moveInput * (Speed * 1.5f), rb.linearVelocityY);
            anim.SetBool("isRunning",true);
            }
            else
            {
                rb.linearVelocity = new Vector2(moveInput * (Speed ), rb.linearVelocityY);
                anim.SetBool("isRunning",false);
            }
        }
    }

    public void OnMove(InputValue value)
    {        
        Debug.Log($"MoveInput: {moveInput}");
        if(!GM.isGameOver && canMove)
        {
        moveInput = value.Get<Vector2>().x;
        }
        else
        {
            moveInput = 0f;
        }

        if(moveInput > 0 )
        {
            Debug.Log("Going Left!!");
            SP.flipX = false;
            anim.SetBool("isLanding", false);
            anim.SetBool("isWalking",true);
            AP.StartWalking();
        }
         else if(moveInput < 0)
        {
            SP.flipX = true;
            Debug.Log("Going Right!!");
            anim.SetBool("isWalking",true);
            AP.StartWalking();
            anim.SetBool("isLanding", false);

        }
        else if(moveInput == 0)
        {
            anim.SetBool("isWalking",false);
            anim.SetBool("isRunning",false);
            AP.StopWalking();
        }
    }

    public void OnJump(InputValue value)
    {
        if(value.isPressed && isGrounded() && !GM.isGameOver && canMove)
        {
            if(ZeroGravity)
            {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, (jumpHeight + addedJump));
            }
            else
            {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, (jumpHeight));
            }
            //isGrounded = false;
            anim.SetBool("isJumping",true);
            AP.StopWalking();
        }
    }
    private bool isGrounded()
    {
        if(Physics2D.BoxCast(coll.bounds.center,coll.bounds.size, 0f, -Vector2.up, .1f, Ground))
        {
        return true;
        }
        else
        {
        return false;
        }
    }

    public void OnCrouch(InputValue value)
    {
        Debug.Log("Crouching");

            if(value.isPressed && MS.sceneName == "LevelTwo"|| value.isPressed && MS.sceneName == "LevelThree")
            {
            isCrouching = true;
            anim.SetBool("isCrouching",true);
            //AP.Crouch();
            }
            else
            {  
            isCrouching = false;
            anim.SetBool("isCrouching",false);
            }   
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if(col.gameObject.CompareTag("Ground"))
        {
            anim.SetBool("isJumping",false);
            anim.SetBool("isLanding", true);
            AP.Landing();
        }
         if(col.gameObject.CompareTag("Slope"))
        {
            speedBoost = true;
            anim.SetBool("isRunning",true);
        }
         // if(col.gameObject.CompareTag("Spike"))
        //{
        //    if(!isCrouching)
        //    {
       //    PF.TakeDamage(5);
       //     }
            //isGrounded = true;
       // }
        if(col.gameObject.CompareTag("Future"))
        {
            GM.GameOver();
        }
        if(col.gameObject.CompareTag("EvilMC"))
        {
            PlayCutscene = true;
        }
    }
    void OnCollisionExit2D(Collision2D col)
    {
        if(col.gameObject.CompareTag("Slope"))
        {
            StartCoroutine(Cooldown(1f));
        }
    }
    
    void OnTriggerEnter2D(Collider2D oth)
    {
        if(oth.CompareTag("Light"))
        {
            Debug.Log("Is touching light");
            touchingLight = true;
            anim.SetBool("isHealing",true);
            AM.PlaySFX(AM.light);

        }
        if(oth.CompareTag("Projectile"))
        {
            if(!isCrouching)
            {
            PF.TakeDamage(5);
            }
        }
         if(oth.CompareTag("EndOfLevel"))
        {
            GM.LevelCompleted();
        }
        if(oth.CompareTag("Mirror"))
        {
            Spawn = true;
        }
    }
       void OnTriggerExit2D(Collider2D oth)
    {
        if(oth.CompareTag("Light"))
        {
            Debug.Log("Is NOT touching light");
            touchingLight = false;
            anim.SetBool("isHealing",false);
        }
    }

}
