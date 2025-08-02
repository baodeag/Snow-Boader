using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    CircleCollider2D playerHead;
    [SerializeField] float loadDelay = 1f;
    [SerializeField] ParticleSystem crashEffect;
    [SerializeField] AudioClip crashSFX; // Reference to the crash sound effect
    
    bool hasCrashed = false; // Variable to track if the player has already crashed
    private void Start()
    {
        playerHead = GetComponent<CircleCollider2D>();
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Ground" && playerHead.IsTouching(other.collider) && !hasCrashed)
        {
            hasCrashed = true; // Set hasCrashed to true when the player hits the ground
            FindObjectOfType<PlayerController>().DisableControls(); // Disable player controls when hitting the ground (insisde PlayerController)
            Debug.Log("Hit my Head!!");
            crashEffect.Play(); // Play the crash effect
            GetComponent<AudioSource>().PlayOneShot(crashSFX); // Play the crash sound effect
            Invoke("ReloadScene", loadDelay); // Delay before reloading the scene
        }
    }
    
    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
