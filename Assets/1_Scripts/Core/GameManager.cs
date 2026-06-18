using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.None;

    public bool IsPlaying => CurrentState == GameState.Playing;
    public bool IsPause => CurrentState == GameState.Pause;
    public bool IsGameOver => CurrentState == GameState.GameOver;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void ChangeState(GameState gameState)
    {
        CurrentState = gameState;
    }
}