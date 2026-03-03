using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementController : MonoBehaviour
{
    public float movementSpeed = 3.0f;
    Vector2 movement = new Vector2 (0, 0);

    Animator animator;
    string animationState = "AnimationState";
    enum CharaState
    {
        walk_east =1,
        walk_west = 2,
        walk_north = 3,
        walk_south = 4,
        idle_south = 5
    }

    Rigidbody2D rb2d;
    // Start is called before the first frame update
    void Start()
    {
        //Rigidbody 2d initialize
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

       
    }

    // Update is called once per frame
    void Update()
    {
        UpdateState();
    }

    void FixedUpdate()
    {
        MoveCharacter();
    }

    private void MoveCharacter()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement.Normalize();
        rb2d.velocity = movement * movementSpeed;

    }

    private void UpdateState()
    {
        if (movement.x > 0)
        {
            animator.SetInteger(animationState, (int)CharaState.walk_east);
        }
        else if (movement.x < 0)
        {
            animator.SetInteger(animationState, (int)CharaState.walk_west);
        }
        else if (movement.y > 0)
        {
            animator.SetInteger(animationState, (int)CharaState.walk_north);
        }
        else if (movement.y < 0)
        {
            animator.SetInteger(animationState, (int)CharaState.walk_south);
        }
        else
        {
            animator.SetInteger(animationState, (int)CharaState.idle_south);
        }
    }
}
