using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer spr;
    public float speed = 7f;
    public float jump = 5f;
    float movement;
    bool isGrounded = false;
    public Transform Deathline;
    public GameObject gameover;
    public bool isDead = false;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spr = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Ground"))
        {
            isGrounded = true;
            anim.SetBool("jump", false);
            transform.SetParent(other.transform);
        }else if (other.CompareTag("Deathline"))
        {
            Debug.Log("Player has died.");
            gameover.SetActive(true);
            isDead = true;
            transform.SetParent(null);
            rb.velocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            isGrounded = false;
            Debug.Log("Player is ungrounded");
            transform.SetParent(other.transform);
        }
    }
   
    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            movement = speed;
            anim.SetBool("run", true);
            spr.flipX = false;
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            movement = -speed;
            anim.SetBool("run", true);
            spr.flipX = true;
        }
        else
        {
            movement = 0f;
            anim.SetBool("run", false);

        }
        rb.velocity = new Vector2(movement, rb.velocity.y);
        if (Input.GetKey(KeyCode.Space) && (isGrounded == true))
        {
            rb.velocity = new Vector2(movement, jump);
            anim.SetBool("jump", true);
        }
        /*if (Deathline != null)
        {
            if (transform.position.y <= Deathline.position.y)
            {
                Debug.Log("Player has died.");
                gameover.SetActive(true);
                isDead = true;
                transform.SetParent(null);
                rb.velocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Static;

            }
        }*/
        

    }

    void Update()
    {
        if (isDead && Input.anyKeyDown)
        {
             SceneManager.LoadScene("SampleScene");
             isDead = false;
        }
    }
}
