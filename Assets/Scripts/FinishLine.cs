using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class FinishLine : MonoBehaviour
{
    [SerializeField] float loadDelay = 0.5f;
    [SerializeField] ParticleSystem finishEffect;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            Debug.Log("Finish Line Reached!");
            finishEffect.Play(); // Play the finish effect
            GetComponent<AudioSource>().Play(); // Play the finish sound
            Invoke("ReloadScene", loadDelay); // Delay before reloading the scene
        }    
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
