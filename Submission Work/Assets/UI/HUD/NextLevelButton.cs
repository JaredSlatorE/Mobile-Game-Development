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
            PlayerLevelService.Instance.LoadLevel(NextLevel);
            gameObject.transform.parent.gameObject.SetActive(false);
        }

        void Start()
        {
            gameObject.GetComponent<Button>().onClick.AddListener(OpenNextLevel);
        }
    }
}