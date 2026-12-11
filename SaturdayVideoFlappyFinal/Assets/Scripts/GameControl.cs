using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameControl : MonoBehaviour
{
    //Creating the variables I need for this script
    public GameObject gameOverText;
    public bool gameOver = false;

    public static GameControl instance;

    public float scrollSpeed = -1.5f;
    private float score = 0;
    public Text scoreText;
    //create two variables 1 for the audio clip for scoring 1 for the audio source to play the sound
    public AudioClip scoreSound;
    AudioSource audioSource;


    //Awake is called before the start function
    void Awake()
    {
        //Check if instance already exists
        if (instance == null)
        {
            //if not, set instance to this
            instance = this;
        }
        //If instance already exists and it's not this:
        else if (instance != this)
        {
            //Then destroy this. This enforces our singleton pattern, meaning there can only ever be one instance of a GameControl.
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        //check if the game is over and the player presses the space bar or clicks the mouse button to restart the game
        if(gameOver == true && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            //Reload the current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

    }

    public void BirdScored()
    {
        //check if the game is over, if so, return and do not allow any further scoring
        if (gameOver)
        { 
            return;
        }
        //if the game is not over, add 1 to the score
        score++;
        scoreText.text = "Score: " + score.ToString();
        //Play the score sound
        audioSource.PlayOneShot(scoreSound);

    }

    public void BirdDied()
    {
        //set the game over text to active
        gameOverText.SetActive(true);
        gameOver = true;

    }
}
