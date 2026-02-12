using System.Linq;
using FishNet.CodeGenerating;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using UnityEngine.InputSystem;

// Inherit from NetworkBehaviour instead of MonoBehaviour
public class PlayerController : NetworkBehaviour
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
        if (context.action.name == "Move")
        {
            OnMove(context.ReadValue<Vector2>());
        }
        if (context.action.name == "Attack" && context.performed)
        {
            GetComponent<PlayerCubeCreator>().OnAttack(context.ReadValueAsButton());
        }
    }

    public void OnMove(Vector2 value)
    {
        _currentMovementInput = value;
    }

    public void Update()
    {
        // Only run this code on the object the local client owns.
        // This prevents us from moving other players' objects.
        if (!IsOwner)
            return;

        Vector3 moveDirection = new Vector3(_currentMovementInput.x, 0f, _currentMovementInput.y);
        if (moveDirection.magnitude > 1f)
            moveDirection.Normalize();

        transform.position += MoveSpeed * Time.deltaTime * moveDirection;
    }

    private void OnDestroy()
    {
        if (localPlayerInput != null)
            localPlayerInput.onActionTriggered -= HandleAction;

    }
}