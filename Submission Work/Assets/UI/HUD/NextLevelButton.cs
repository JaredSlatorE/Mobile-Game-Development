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
            if (PlayerLevelService.Instance.LoadLevelFromIndex(PlayerLevelService.CurrentLevelIndex + 1))
            {
                gameObject.transform.parent.gameObject.SetActive(false);
            }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        }

        void Start()
        {
            gameObject.GetComponent<Button>().onClick.AddListener(OpenNextLevel);
        }
    }
}