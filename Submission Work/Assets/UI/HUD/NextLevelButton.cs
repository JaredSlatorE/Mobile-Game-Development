using Level.Loading;
using Player.Level;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Level.UI
{
    public class NextLevelButton : MonoBehaviour
    {
        public void OpenNextLevel()
        {
            if (LevelOrderService.GetLevelFromIndex(PlayerLevelService.CurrentLevelIndex + 1).LevelPrefab == null)
            {
                SceneManager.LoadScene("MainMenu");
            }
            else
            {
                PlayerLevelService.Instance.LoadLevelFromIndex(PlayerLevelService.CurrentLevelIndex + 1);
                gameObject.transform.parent.gameObject.SetActive(false);
            }
        }

        void Start()
        {
            gameObject.GetComponent<Button>().onClick.AddListener(OpenNextLevel);
        }
    }
}