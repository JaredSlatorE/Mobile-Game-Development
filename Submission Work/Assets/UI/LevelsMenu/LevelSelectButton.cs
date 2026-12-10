using Game.State;
using Level.Loading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Level.UI
{
    public class LevelUIButton : MonoBehaviour
    {
        public TMP_Text ButtonText;
        public Button button;
        private LevelData LocalData;
        public void Setup(LevelData Data)
        {
            LocalData = Data;
            ButtonText.text = $"Level {Data.LevelNumber}";
            button.onClick.AddListener(OnClick);
        }

        public void OnClick()
        {
            GameStateService.SELECTED_LEVEL = LocalData.LevelNumber;
            Debug.Log(GameStateService.SELECTED_LEVEL);
            SceneManager.LoadScene("GameScene");
        }
    }
}