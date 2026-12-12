
using System;
using UnityEngine;
using UnityEngine.SceneManagement;  

public class CollisionHandeller : MonoBehaviour
{
    [SerializeField] float loadscenedelay = 2f; // Delay time before loading the next scene after a collision

    [SerializeField] AudioClip crashsound; // Sound to play when a collision occurs
    [SerializeField] AudioClip successsound;
    [SerializeField] ParticleSystem successparticles;
    [SerializeField] ParticleSystem crashparticles;


    AudioSource audiosource; // Reference to the AudioSource component for playing sounds

    bool isContrallable = true; // Flag to determine if the player can control the character
    void Awake()
    {
        audiosource = GetComponent<AudioSource>(); // Get the AudioSource component attached to the same GameObject
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        // Initialization code can be added here if needed
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (!isContrallable) { return; } // If the player is not controllable, exit the method to prevent further processing of collisions
        
        switch (collision.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("This thing is friendly");
                break;
            case "Finish":
                startSuccessSequence();
                Debug.Log("You win!");
                break;
            default:
                startcrashsequence();
                break;
        }
    }

    private void startSuccessSequence()
    {
        isContrallable = false; // Set the player to be uncontrollable to prevent further input
        audiosource.Stop(); // Stop any currently playing audio to ensure the success sound is heard clearly
        audiosource.PlayOneShot(successsound); // Play the success sound effect
        successparticles.Play(); // Play the success particle effect
        GetComponent<Movement>().enabled = false; // Disable the Movement script to stop player movement
        Invoke("Loadscene", loadscenedelay);
    }

    private void startcrashsequence()
    {
        isContrallable = false; // Set the player to be uncontrollable to prevent further input
        audiosource.Stop(); // Stop any currently playing audio to ensure the crash sound is heard clearly
        audiosource.PlayOneShot(crashsound); // Play the crash sound effect
        crashparticles.Play(); // Play the crash particle effect
        GetComponent<Movement>().enabled = false; // Disable the Movement script to stop player movement
        Invoke("Reaload", loadscenedelay);
    }

    void Loadscene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex; // Get the index of the current active scene
        int nextScene = currentSceneIndex + 1; // Calculate the index of the next scene (current scene index + 1)

        if (nextScene == SceneManager.sceneCountInBuildSettings)
        {
            nextScene = 0; // If the next scene index exceeds the total number of scenes, reset to the first scene
        }

        SceneManager.LoadScene(nextScene); // Loads the scene with index 1 in the build settings


        }

        void Reaload()
        {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex; // Get the index of the current active scene
        SceneManager.LoadScene(currentSceneIndex); // Reloads the current scene, which is the first scene in the build settings
        }
    
    
}
