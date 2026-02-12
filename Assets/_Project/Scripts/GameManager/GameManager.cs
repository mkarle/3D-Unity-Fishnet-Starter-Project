using FishNet.Connection;
using FishNet.Managing.Scened;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-9999)]
public class GameManager : NetworkBehaviour
{
    private byte currentPlayerId = 0;
    [SerializeField] private GameObject playerPrefab;
    public readonly SyncVar<int> PlayerCount = new(0);
    public readonly SyncDictionary<PlayerId, NetworkObject> Players = new();
    public readonly SyncDictionary<PlayerId, NetworkConnection> PlayerConnections = new();



    public static GameManager Instance
    { get; private set; }



    private void Awake()
    {
        // Simple Singleton enforcement
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public override void OnStartClient()
    {
        RequestSpawns();
        MainMenu.Instance.RegisterGameManager();
    }

    public void StartGame()
    {
        ServerStartGame();
    }

    private void RequestSpawns()
    {
        if (!IsClientStarted) return;
        int localPlayerCount = PlayerInputManager.instance.playerCount;
        ServerSpawnPlayers(localPlayerCount, LocalConnection);
    }

    [ServerRpc(RequireOwnership = false)]
    private void ServerSpawnPlayers(int playerCount, NetworkConnection conn = null)
    {
        if (!conn.Scenes.Contains(gameObject.scene))
        {
            SceneManager.AddConnectionToScene(conn, gameObject.scene);
        }

        for (int i = 0; i < playerCount; i++)
        {
            NetworkObject obj = NetworkManager.GetPooledInstantiated(playerPrefab, asServer: true);
            Spawn(obj, conn, gameObject.scene);
            PlayerId playerId = new(currentPlayerId++);
            Players[playerId] = obj;
            PlayerConnections[playerId] = conn;
            PlayerCount.Value = Players.Count;
            if (obj.TryGetComponent(out PlayerController playerController))
            {
                playerController.LocalInputIndex.Value = i;
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void ServerStartGame()
    {
        var sceneLoadData = new SceneLoadData("SampleScene");
        SceneManager.LoadGlobalScenes(sceneLoadData);
        ClientStartGame();
    }

    [ObserversRpc]
    private void ClientStartGame()
    {
        MainMenu.Instance.Hide();
    }
}