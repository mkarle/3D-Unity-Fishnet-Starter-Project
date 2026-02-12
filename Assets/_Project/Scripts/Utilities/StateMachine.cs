using System;
using UnityEngine;

/// <summary>
/// Manages state transitions and notifies subscribers of state changes.
/// </summary>
public class StateMachine : MonoBehaviour
{
  /// <summary>
  /// Event fired whenever the state changes.
  /// Passes the previous state and the new state.
  /// </summary>
  public event Action<State, State> OnStateChanged;

  private State _currentState;

  public State CurrentState => _currentState;

  private void Update()
  {
    _currentState?.OnUpdate();
  }

  /// <summary>
  /// Changes to a new state, calling OnExit on the current state and OnEnter on the new state.
  /// </summary>
  /// <param name="newState">The state to transition to.</param>
  public void ChangeState(State newState)
  {
    if (newState == null)
    {
      Debug.LogError("StateMachine: Attempted to change to a null state!");
      return;
    }

    if (_currentState == newState)
    {
      Debug.LogWarning("StateMachine: Already in state " + newState.GetType().Name);
      return;
    }

    State previousState = _currentState;

    _currentState?.OnExit();
    _currentState = newState;
    _currentState.OnEnter();

    OnStateChanged?.Invoke(previousState, _currentState);
  }

  /// <summary>
  /// Gets the current state as a specific type.
  /// </summary>
  public T GetCurrentState<T>() where T : State
  {
    return _currentState as T;
  }

  /// <summary>
  /// Checks if currently in a specific state type.
  /// </summary>
  public bool IsInState<T>() where T : State
  {
    return _currentState is T;
  }
}
