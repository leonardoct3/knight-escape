using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameObject endGamePanel;
    public GameObject hudContainer;
    public TMP_Text finalTimeText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        GameController.Init();
        if (hudContainer != null)
        {
            hudContainer.SetActive(true);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (!GameController.GameOver)
        {
            GameController.Timer += Time.deltaTime;
            
            if (GameController.Timer >= GameController.MaxTime)
            {
                GameController.IsTimeOut = true;
                GameController.Timer = GameController.MaxTime; // cap it
            }
        }
        else if (!endGamePanel.activeSelf)
        {
            endGamePanel.SetActive(true);
            
            if (hudContainer != null)
            {
                hudContainer.SetActive(false);
            }

            if (finalTimeText != null)
            {
                string resultMessage = "";
                if (GameController.PlayerHealth <= 0)
                {
                    resultMessage = "Caught by Enemy!\n\n";
                }
                else if (GameController.IsTimeOut)
                {
                    resultMessage = "Time's up!\n\n";
                }
                else
                {
                    resultMessage = "Level Completed!\n\n";
                }

                resultMessage += $"Score: {GameController.Score} | Time: {GameController.Timer:F1}s\n";
                resultMessage += $"Health: {GameController.PlayerHealth}";

                finalTimeText.text = resultMessage;
            }
        }
    }
}
