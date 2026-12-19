using UnityEngine;

[RequireComponent(typeof(TargetSpawner))]
[RequireComponent(typeof(ClickInputHandler))]
public class GameManager : MonoBehaviour
{
    [SerializeField] private string playerName = "Player 1";
    [SerializeField] private float roundDuration = 30f;

    private PlayerStats playerStats;
    private TargetSpawner targetSpawner;
    private ClickInputHandler clickInputHandler;
    private bool isGameRunning;

    private void Awake()
    {
        targetSpawner = GetComponent<TargetSpawner>();
        clickInputHandler = GetComponent<ClickInputHandler>();
    }

    private void Start()
    {
        targetSpawner.Configure(HandleTargetScored, HandleBonusTime);
        StartGame();
    }

    public void StartGame()
    {
        playerStats = new PlayerStats(playerName, roundDuration);
        isGameRunning = true;
        clickInputHandler.SetInputEnabled(true);
        targetSpawner.ResetSpawner();
    }

    private void Update()
    {
        if (isGameRunning)
        {
            playerStats.ReduceTime(Time.deltaTime);
            targetSpawner.UpdateSpawner(Time.deltaTime);

            if (playerStats.RemainingTime <= 0f)
            {
                EndGame();
            }
        }
        else if (clickInputHandler.IsRestartPressed())
        {
            StartGame();
        }
    }

    private void HandleTargetScored(int points)
    {
        if (isGameRunning)
        {
            playerStats.AddScore(points);
        }
    }

    private void HandleBonusTime(float seconds)
    {
        if (isGameRunning)
        {
            playerStats.AddTime(seconds);
        }
    }

    private void EndGame()
    {
        isGameRunning = false;
        clickInputHandler.SetInputEnabled(false);
        targetSpawner.ClearAll();
    }

    private void OnGUI()
    {
        if (playerStats == null)
        {
            return;
        }

        GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 22;
        labelStyle.fontStyle = FontStyle.Bold;
        labelStyle.normal.textColor = Color.white;

        GUI.Label(new Rect(20, 20, 400, 35), "Player: " + playerStats.PlayerName, labelStyle);
        GUI.Label(new Rect(20, 55, 400, 35), "Score: " + playerStats.Score, labelStyle);
        GUI.Label(new Rect(20, 90, 400, 35), "Time: " + Mathf.CeilToInt(playerStats.RemainingTime) + "s", labelStyle);

        GUIStyle hintStyle = new GUIStyle(GUI.skin.label);
        hintStyle.fontSize = 15;
        hintStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(20, 130, 550, 30), "Green: +10 | Cyan (Moving): +30 | Red (2 Hits): +80 | Magenta: +3s", hintStyle);

        if (!isGameRunning)
        {
            GUIStyle gameOverStyle = new GUIStyle(GUI.skin.label);
            gameOverStyle.fontSize = 36;
            gameOverStyle.fontStyle = FontStyle.Bold;
            gameOverStyle.alignment = TextAnchor.MiddleCenter;
            gameOverStyle.normal.textColor = Color.yellow;

            float centerX = Screen.width * 0.5f;
            float centerY = Screen.height * 0.5f;

            GUI.Label(new Rect(centerX - 200, centerY - 80, 400, 50), "GAME OVER", gameOverStyle);
            GUI.Label(new Rect(centerX - 200, centerY - 30, 400, 40), "Final Score: " + playerStats.Score, gameOverStyle);

            if (GUI.Button(new Rect(centerX - 110, centerY + 30, 220, 45), "Play Again (or Press R)"))
            {
                StartGame();
            }
        }
    }
}