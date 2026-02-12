using System.Linq;
using FishNet.CodeGenerating;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using UnityEngine.InputSystem;

// Inherit from NetworkBehaviour instead of MonoBehaviour
public class PlayerUiController : NetworkBehaviour
{
    public readonly SyncVar<int> LocalInputIndex = new();

    [SerializeField]

    private PlayerInput localPlayerInput;

    public float MoveSpeed = 5f;
    private Vector2 _currentMovementInput;

    public override void OnStartClient()
    {
        if (!IsOwner) return;
        localPlayerInput = Object.FindObjectsByType<PlayerInput>(FindObjectsSortMode.None).FirstOrDefault(x => x.playerIndex == LocalInputIndex.Value);
        if (localPlayerInput == null)
        {
            Debug.LogError($"No PlayerInput found for player index {LocalInputIndex.Value}");
            return;
        }
        localPlayerInput.onActionTriggered += HandleAction;
    }

    private void HandleAction(InputAction.CallbackContext context)
    {

    }

    private void OnDestroy()
    {
        if (localPlayerInput != null)
            localPlayerInput.onActionTriggered -= HandleAction;

    }
}