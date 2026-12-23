using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationHandler : MonoBehaviour
{
    private float playerInput = 0;
    private Animator animator;
    private PlayerMovement PlayerMovement;
    private Rigidbody2D rb;
    private bool stopped = false;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        PlayerMovement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!stopped)
        {
            animator.SetFloat("VerticalVelocity", rb.velocity.y);
            animator.SetBool("isGrounded", PlayerMovement.isGrounded);

            playerInput = Input.GetAxisRaw("Horizontal");
            if (playerInput != 0)
            {
                animator.SetBool("isRunning", true);
            }
            else
                animator.SetBool("isRunning", false);
        }

    }

    public void stop()
    {
        stopped = true;
        animator.SetBool("isRunning", false);
        animator.SetBool("isGrounded", true);
    }

    public void hurt()
    {
        animator.SetTrigger("Hurt");
    }

    public void LightupL()
    {
        animator.SetTrigger("LightupL");
    }

    public void LightupR()
    {
        animator.SetTrigger("LightupR");
    }

    public void resume()
    {
        stopped = false;
    }

    public float WaitUntilEndOfAnimation()
    {
        return animator.GetCurrentAnimatorStateInfo(0).length;
    }
}
