using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueAmount = 1f;
    [SerializeField] float boostSpeed = 30f;
    [SerializeField] float baseSpeed = 20f;

    Rigidbody2D rb2d;
    SurfaceEffector2D surfaceEffector2D;
    bool canMove = true; // Variable to control if the player can move

    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindObjectOfType<SurfaceEffector2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (canMove)
        {
            RotatePlayer(); // Call the RotatePlayer method to handle rotation input
            RespondToBoost();
        }
    }

    public void DisableControls()
    {
        canMove = false; // Disable player controls
    }
    void RespondToBoost()
    {
        if(Input.GetKey(KeyCode.UpArrow)) //if player presses up arrow key, the character will move forward
        {
            surfaceEffector2D.speed = boostSpeed; // Set the speed of the SurfaceEffector2D to boost speed
        }
        else //if player does not press up arrow key, the character will move at base speed
        {
            surfaceEffector2D.speed = baseSpeed; // Set the speed of the SurfaceEffector2D to base speed
        }
    }

    void RotatePlayer()
    {
        if (Input.GetKey(KeyCode.LeftArrow)) //if player presses left arrow key, the character will rotate left
        {
            rb2d.AddTorque(torqueAmount); // Add torque to the Rigidbody2D to rotate left
        }
        else if (Input.GetKey(KeyCode.RightArrow)) //if player presses right arrow key, the character will rotate right
        {
            rb2d.AddTorque(-torqueAmount); // Add torque to the Rigidbody2D to rotate right
        }
    }
}
