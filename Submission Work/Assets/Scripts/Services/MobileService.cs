using Game.State;
using NUnit.Framework.Constraints;
using Player.Level;
using Unity.VisualScripting;
using UnityEngine;

namespace Mobile
{
    public class MobileService : MonoBehaviour
    {
        public GameObject PauseMenuAsset;
        public static MobileService instance;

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
                if (!PauseMenu.IsUnityNull()) {return;}
                PauseMenu = Instantiate(PauseMenuAsset);
                PauseMenu.transform.SetParent(PlayerLevelService.HUD.transform);
                Time.timeScale = 0;
            }
        }
    }
}