using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public bool isGameStarted = false;
    public bool isGameOver = false;
    public int currentLap = 1;
    public int totalLaps = 3;
    public float elapsedTime = 0f;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Update()
    {
        if (isGameStarted && !isGameOver)
        {
            elapsedTime += Time.deltaTime;
        }
    }

    public void StartGame()
    {
        isGameStarted = true;
        isGameOver = false;
        currentLap = 1;
        elapsedTime = 0f;
    }

    public void EndGame()
    {
        isGameOver = true;
        isGameStarted = false;
    }

    public void CompleteLap()
    {
        currentLap++;
        if (currentLap > totalLaps)
        {
            EndGame();
        }
    }
}
