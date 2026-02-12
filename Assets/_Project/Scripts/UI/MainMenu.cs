using TMPro;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    private const string GAME_READY = "Client started. Ready to start a game.";
    private const string PLAYER_COUNT = "Player count: {0}";

    public static MainMenu Instance { get; private set; }

    [SerializeField]
    private TMP_Text networkStatusText;
    [SerializeField]
    private TMP_Text playerCountText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        Instance = null;
    }

    public void RegisterGameManager()
    {
        UpdateStatus();
        GameManager.Instance.PlayerCount.OnChange += UpdateStatus;
    }

    private void UpdateStatus(int oldCount = 0, int newCount = 0, bool asServer = false)
    {
        networkStatusText.text = GAME_READY;
        playerCountText.text = string.Format(PLAYER_COUNT, GameManager.Instance.PlayerCount.Value);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
    public void Show()
    {
        gameObject.SetActive(true);
    }
}
