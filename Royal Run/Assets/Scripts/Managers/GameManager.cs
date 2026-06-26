using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] TMP_Text timeText;
    [SerializeField] PlayerController playerController;
    [SerializeField] GameObject gameOverText;
    [SerializeField] float stratTime = 20f;

    bool isGameOver;
    float timeLeft;

    public bool GameOver => isGameOver;
    void Start()
    {
        timeLeft = stratTime;
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver)
            return;
        DecreaseTime();
    }
    public void IncreaseTime(float Amount)
    {
        timeLeft += Amount;
    }
    void DecreaseTime()
    {
        timeLeft -= Time.deltaTime;
        timeText.text = timeLeft.ToString("F2");
        if (timeLeft < 0)
        {
            HandleGameOver();
        }
    }
    
    void HandleGameOver()
    {
        isGameOver = true;
        playerController.enabled = false;
        gameOverText.SetActive(true);
        Time.timeScale = 0.1f;
    }
}
