using Level.Loading;
using TMPro;
using UI.MainMenu;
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
            MainMenuService.SELECTED_LEVEL = LocalData.LevelNumber;
            Debug.Log(MainMenuService.SELECTED_LEVEL);
            SceneManager.LoadScene("TestScene");
        }
    }
}