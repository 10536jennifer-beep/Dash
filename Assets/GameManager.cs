using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject ground;
    public GameObject player;
    public GameObject groundMaker;
    public GameObject gameTitle;
    bool gameStarted = false;
    public AudioManager musicPlayer;
    float distance = 0f;
    public TextMeshProUGUI score;
    public TextMeshProUGUI finalScore;
    float finalDistance = 0f;
    public PlayerMovement playerMovement;
    bool isGameOver = false;

    // Start is called before the first frame update
    void Start()
    {
        musicPlayer.PlayTitle();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameStarted == false && Input.GetKeyDown(KeyCode.Return))
        {
            StartGame();
        }
        if (gameStarted)
        {
            distance += GroundMove.speed * Time.deltaTime;
            score.text = $"{distance:F0} m";
        }
        if (playerMovement.isDead && !isGameOver)
        {
            GameOver();
        }
    }
    void StartGame()
    {
        gameStarted = true;
        ground.SetActive(true);
        player.SetActive(true);
        score.gameObject.SetActive(true);
        groundMaker.SetActive(true);
        gameTitle.SetActive(false);
        musicPlayer.StopAudio();
        musicPlayer.Playbgm();
    }
    void GameOver()
    {
        isGameOver = true;
        finalDistance = distance;
        score.gameObject.SetActive(false);
        finalScore.gameObject.SetActive(true);
        finalScore.text = $"{finalDistance:F0} m";
    }
}
