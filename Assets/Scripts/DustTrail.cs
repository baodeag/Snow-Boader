using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DustTrail : MonoBehaviour
{
    [SerializeField] ParticleSystem dustEffect; // Reference to the ParticleSystem for dust effect

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Ground") // Check if the object collided with has the tag "Ground"
        {
            dustEffect.Play(); // Play the dust effect when colliding with the ground
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Ground") // Check if the object exited collision with the tag "Ground"
        {
            dustEffect.Stop(); // Stop the dust effect when no longer colliding with the ground
        }
    }
}
