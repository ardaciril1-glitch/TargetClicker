public class PlayerStats
{
    private string playerName;
    private int score;
    private float remainingTime;
    private float maxTime;

    public string PlayerName
    {
        get { return playerName; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                playerName = "Player";
            }
            else
            {
                playerName = value;
            }
        }
    }

    public int Score
    {
        get { return score; }
        set
        {
            if (value < 0)
            {
                score = 0;
            }
            else
            {
                score = value;
            }
        }
    }

    public float RemainingTime
    {
        get { return remainingTime; }
        set
        {
            if (value < 0f)
            {
                remainingTime = 0f;
            }
            else if (value > maxTime)
            {
                remainingTime = maxTime;
            }
            else
            {
                remainingTime = value;
            }
        }
    }

    public PlayerStats(string name, float startTime)
    {
        maxTime = 60f;
        PlayerName = name;
        Score = 0;
        RemainingTime = startTime > 0f ? startTime : 30f;
    }

    public void AddScore(int amount)
    {
        Score += amount;
    }

    public void ReduceTime(float deltaTime)
    {
        RemainingTime -= deltaTime;
    }

    public void AddTime(float bonusSeconds)
    {
        RemainingTime += bonusSeconds;
    }
}