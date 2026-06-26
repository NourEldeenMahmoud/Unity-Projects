using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    [SerializeField] GameManager gameManager;

    int score = 0;
    public void IncreaseScore(int scoreAmount)
    {
        if (gameManager.GameOver)
            return;
        score += scoreAmount;
        scoreText.text = score.ToString();
    }

}
