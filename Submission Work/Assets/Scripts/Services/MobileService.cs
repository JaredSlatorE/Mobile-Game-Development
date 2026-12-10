using Game.State;
using NUnit.Framework.Constraints;
using Player.Level;
using Unity.VisualScripting;
using UnityEngine;

namespace Mobile
{
    public class MobileService : MonoBehaviour
    {
        public static MobileService instance;

        public bool GamePaused = false;

        private GameObject PauseMenu;
        public void Start()
        {
            if (!instance)
            {
                instance = this;
                GameStateService.OnStateChanged.AddListener(OnStateChanged);
                OnStateChanged(GameStateService.State);
                
            }
            else { Destroy(this); }
        }

        private void OnStateChanged(GameState State)
        {
            if (GameStateService.State == GameState.Ingame)
            {
            }
        }

        public void OnApplicationFocus(bool focus)
        {
            if (!focus && GameStateService.State == GameState.Ingame)
            {
                SetGamePauseState(true);
            }
        }

        public void SetGamePauseState(bool state)
        {
            PauseMenu = PlayerLevelService.HUD.transform.Find("PauseMenu").gameObject;
            if (PauseMenu.IsUnityNull()) {return;}
            if (state)
            {
                PauseMenu.SetActive(true);
                Time.timeScale = 0;
                Debug.Log("Hi");
            }
            else
            {
                Time.timeScale = 1;
                PauseMenu.SetActive(false);
            }
            GamePaused = state;
        } 
    }
}