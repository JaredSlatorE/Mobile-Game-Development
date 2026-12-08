using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.LowLevel;

namespace Game.State
{
    public enum GameState
    {
        Ingame,
        Menu,
    }
    public static class GameStateService
    {
        public static int SELECTED_LEVEL = 0;
        public static GameState State;
        public static UnityEvent<GameState> OnStateChanged = new UnityEvent<GameState>();

        public static void ChangeGameState(GameState ToState)
        {
            State = ToState;
            OnStateChanged.Invoke(ToState);
        }
    }

}