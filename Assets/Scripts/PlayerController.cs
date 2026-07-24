using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    public float jumpH, speed, playerStartYPos = 2.846f, walkingSpeed = 0.2f, runSpeed;
    float sSpeed;
    float dir, walkTime;
    bool isGrounded;
    public Camera cam;
    public Vector3 cameraPos;
    public Transform playerimage;
    public Sprite stand, walk, jump;
    public float stepSpeed;
    float steptime;
    float doubleJumpTime, dashTime, runTime;
    public float djt, dashT, rt;
    bool isDashing = false, isRunning = false;
    public int dashDamage = 10;
    public bool canWalk = true;
    string floorType;

    public bool didDash, didDoubleJump, didSprint;

    Sprite anti(Sprite s)
    {
        if (s == walk) return stand;
        return walk;
    }

    private void Start()
    {
        Cursor.visible = false;
        cameraPos = cam.transform.position;
        sSpeed = speed;
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (GetComponent<Fighting>().isDead) return;
        dir = Input.GetAxis("Horizontal");

        if (doubleJumpTime < djt) doubleJumpTime += Time.deltaTime;
        if (dashTime < dashT) dashTime += Time.deltaTime;
        if (runTime < rt && !isRunning) runTime += Time.deltaTime;


        /*if (isSliding)
            material.friction = 15f;
        else
            material.friction = .4f;
        GetComponent<Collider2D>().sharedMaterial = material;*/

        if (Input.GetKey(KeyBinds.Instance.sprint) && runTime > 0)
        {
            isRunning = true;
            speed = runSpeed;
            didSprint = true;
            runTime -= Time.deltaTime * 3;
            if (runTime <= 0)
            {
                speed = sSpeed;
                Invoke("ResetRunTime", 2);
            }
        }
        else if (isRunning)
        {
            speed = sSpeed;
            Invoke("ResetRunTime", 2);
        }

        UI.Instance.ModifyBar("RunBar", runTime / rt);

        doubleJumpTime = Mathf.Min(doubleJumpTime, djt);
        UI.Instance.ModifyBar("DoubleJumpBar", doubleJumpTime / djt);
        dashTime = Mathf.Min(dashTime, dashT);
        UI.Instance.ModifyBar("DashBar", dashTime / dashT);

        if(dir > 0)
            playerimage.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
        else if(dir < 0)
            playerimage.rotation = Quaternion.Euler(new Vector3(0, 180, 0));

        if(!isDashing && canWalk)
            rb.velocity = new Vector2(dir * speed, rb.velocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            SoundManager.Instance.StepSfx(floorType, "Jump");
            Jump();
        }
        else if (Input.GetKeyDown(KeyCode.Space) && doubleJumpTime >= djt)
        {
            DoubleJump();
            didDoubleJump = true;
        }

        if (Input.GetKeyDown(KeyBinds.Instance.dash) && dashTime >= dashT)
        {
            Dash();
            didDash = true;
        }

        if (cam)
        {
            cam.transform.position = new Vector3(transform.position.x, cameraPos.y, cameraPos.z);
        }

        if (dir == 0) playerimage.GetComponent<SpriteRenderer>().sprite = stand;

        if (isGrounded && dir != 0)
        {
            walkTime += Time.deltaTime;
            if(walkTime >= walkingSpeed)
            {
                walkTime = 0;
                playerimage.GetComponent<SpriteRenderer>().sprite = anti(playerimage.GetComponent<SpriteRenderer>().sprite);
            }
        }
        if(!isGrounded) playerimage.GetComponent<SpriteRenderer>().sprite = jump;

        if (isGrounded && rb.velocity != Vector2.zero)
        {
            steptime += Time.deltaTime;
            if(steptime >= stepSpeed)
            {
                steptime = 0;
                if (speed == sSpeed)
                    SoundManager.Instance.StepSfx(floorType, "Walk");
                else
                    SoundManager.Instance.StepSfx(floorType, "Run");
            }
        }
    }

    void ResetRunTime()
    {
        isRunning = false;
    }

    void DoubleJump()
    {
        doubleJumpTime = 0;
        Jump();
    }

    void Dash()
    {
        isDashing = true;
        dashTime = 0;
        rb.velocity = new Vector2(rb.velocity.x * 10, rb.velocity.y);
        SoundManager.Instance.CustomSfx(SoundManager.Instance.dash);
        Invoke("DeDash", .1f);
    }

    void DeDash()
    {
        isDashing = false;
        rb.velocity = new Vector2(rb.velocity.x / 10, rb.velocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Floor")
        {
            floorType = collision.gameObject.GetComponent<Identificator>().id;
            playerimage.GetComponent<SpriteRenderer>().sprite = stand;
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Floor")
        {
            isGrounded = false;
        }
    }

    void Jump()
    {
        playerimage.GetComponent<SpriteRenderer>().sprite = jump;
        rb.velocity += Vector2.up * jumpH;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Enemy" && isDashing)
        {
            collision.gameObject.GetComponent<Enemy>().GetDamage(dashDamage);
        }
    }
}
