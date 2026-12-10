using Game.State;
using Mobile;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;
using UnityEngine.UI;

namespace UI.Click {
    public class OpenLevelOnClickScript : MonoBehaviour
    {
        public string SceneName;
        private Button Button;
        public bool RunWhenPaused = false;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            Button = gameObject.GetComponent<Button>();
            Button.onClick.AddListener(click);
        }

        // Update is called once per frame
        void click()
        {
            if (MobileService.instance)
            {
                if (MobileService.instance.GamePaused && !RunWhenPaused)
                {
                    return;
                }
            }

            if (RunWhenPaused) {MobileService.instance.SetGamePauseState(false);}
            SceneManager.LoadScene(SceneName);
            GameStateService.State = GameState.Ingame;
        }
    }
}
