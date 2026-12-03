using Player.Level;
using UnityEngine;
using UnityEngine.UI;

namespace Level.UI
{
    public class NextLevelButton : MonoBehaviour
    {
        public GameObject NextLevel; 
        public void OpenNextLevel()
        {
            Debug.Log(PlayerLevelService.CurrentLevelIndex + 1);
            PlayerLevelService.Instance.LoadLevelFromIndex(PlayerLevelService.CurrentLevelIndex + 1);
            gameObject.transform.parent.gameObject.SetActive(false);
        }

        void Start()
        {
            gameObject.GetComponent<Button>().onClick.AddListener(OpenNextLevel);
        }
    }
}