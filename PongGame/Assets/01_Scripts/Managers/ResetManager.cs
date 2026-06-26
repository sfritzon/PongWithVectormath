using UnityEngine;

public class ResetManager : MonoBehaviour
{
    private BallController _ball;
    private ScoreManager _scoreManager;
    private ScoreUI _scoreUI;


    void Start()
    {
        _ball = FindObjectOfType<BallController>();
        _scoreManager = ScoreManager.Instance;
        _scoreUI = FindObjectOfType<ScoreUI>();
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetGame();
        }
    }


    public void ResetGame()
    {
        Time.timeScale = 1f;  // Unfreeze game
        
        AudioManager.Instance?.StopGameMusic();
        AudioManager.Instance?.PlayGameMusic();
        
        _scoreManager.ResetScores();
        _ball.ResetBall();
        _scoreUI.HideWinMessage();
        _scoreManager.DeleteSave();
    }
}
