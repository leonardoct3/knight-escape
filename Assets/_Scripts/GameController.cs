using UnityEngine;

public static class GameController
{
    public static int Score;
    private static int _collectableCount;
    public static float Timer;
    public static float MaxTime = 30f;
    public static bool IsTimeOut;
    public static int PlayerHealth;

    public static bool GameOver => _collectableCount <= 0 || IsTimeOut || PlayerHealth <= 0;
    
    public static void Init()
    {
        Score = 0;
        PlayerHealth = 3;
        _collectableCount = 4;
        Timer = 0f;
        IsTimeOut = false;
    }

    public static void Collect()
    {
        Score += 10;
        _collectableCount--;
    }

    public static void HitEnemy()
    {
        PlayerHealth--;
    }
}