using UnityEngine;

/// <summary>
/// Base class for all game states.
/// </summary>
public abstract class State
{
  /// <summary>
  /// Called when entering this state.
  /// </summary>
  public virtual void OnEnter()
  {
  }

  /// <summary>
  /// Called when exiting this state.
  /// </summary>
  public virtual void OnExit()
  {
  }

  /// <summary>
  /// Called every frame while in this state.
  /// </summary>
  public virtual void OnUpdate()
  {
  }
}

/// <summary>
/// State for waiting for players to join the game.
/// </summary>
public class WaitingForPlayersState : State
{
  public override void OnEnter()
  {
    Debug.Log("Entering WaitingForPlayers state");
  }

  public override void OnExit()
  {
    Debug.Log("Exiting WaitingForPlayers state");
  }

  public override void OnUpdate()
  {
  }
}

/// <summary>
/// State for starting the game.
/// </summary>
public class StartingGameState : State
{
  public override void OnEnter()
  {
    Debug.Log("Entering StartingGame state");
  }

  public override void OnExit()
  {
    Debug.Log("Exiting StartingGame state");
  }

  public override void OnUpdate()
  {
  }
}

/// <summary>
/// State for when the game is actively running.
/// </summary>
public class InGameState : State
{
  public override void OnEnter()
  {
    Debug.Log("Entering InGame state");
  }

  public override void OnExit()
  {
    Debug.Log("Exiting InGame state");
  }

  public override void OnUpdate()
  {
  }
}

/// <summary>
/// State for when the game has ended.
/// </summary>
public class EndGameState : State
{
  public override void OnEnter()
  {
    Debug.Log("Entering EndGame state");
  }

  public override void OnExit()
  {
    Debug.Log("Exiting EndGame state");
  }

  public override void OnUpdate()
  {
  }
}
