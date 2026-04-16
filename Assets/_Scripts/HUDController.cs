using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI healthText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {GameController.Score}";
        }

        if (timeText != null)
        {
            timeText.text = $"Time: {Mathf.Ceil(GameController.Timer)} / {GameController.MaxTime} s";
        }

        if (healthText != null)
        {
            healthText.text = $"Health: {GameController.PlayerHealth}";
        }
    }
}
