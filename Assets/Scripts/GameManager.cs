using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public BallServe ballServe;
    public int winScore = 11;
    public TMP_Text scoreText;

    private int leftScore = 0;
    private int rightScore = 0;
    private bool gameOver = false;

    void Start()
    {
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"{leftScore}   {rightScore}";
    }

    public void RightScored()
    {
        if (gameOver) return;

        rightScore++;
        Debug.Log($"Score: Left {leftScore} - Right {rightScore}");
        UpdateScoreUI();

        if (rightScore >= winScore)
        {
            StartCoroutine(GameOver("Right Wins!"));
            return;
        }

        ballServe.Serve(-1);
    }

    public void LeftScored()
    {
        if (gameOver) return;

        leftScore++;
        Debug.Log($"Score: Left {leftScore} - Right {rightScore}");
        UpdateScoreUI();

        if (leftScore >= winScore)
        {
            StartCoroutine(GameOver("Left Wins!"));
            return;
        }

        ballServe.Serve(1);
    }

    IEnumerator GameOver(string message)
    {
        gameOver = true;

        var rb = ballServe.GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = Vector3.zero;

        if (scoreText != null)
            scoreText.text = message;

        yield return new WaitForSeconds(2f);
        Debug.Log("Quitting game");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
