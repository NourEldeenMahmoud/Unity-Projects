using TMPro;
using UnityEngine;

public class Scoreboard : MonoBehaviour
{
    int score = 0;
    [SerializeField] TMP_Text scoreboardText; 
    public void AddScore(int points)
    {
        score += points;
        scoreboardText.text = score.ToString();
    }

}
