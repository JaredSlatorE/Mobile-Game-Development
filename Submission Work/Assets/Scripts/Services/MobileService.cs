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
                if (GamePaused) {return;}
                if (!PauseMenu) {PauseMenu = PlayerLevelService.HUD.transform.Find("PauseMenu").gameObject;}
                GamePaused = true;
                Debug.Log(PauseMenu);
                PauseMenu.SetActive(true);
                Time.timeScale = 0;
            }
        }
    }
}