using Player.Level;
using UnityEngine;
using UnityEngine.UI;

namespace Level.UI
{
    public class RetryButton : MonoBehaviour
    {
        private Button Button;
        void Start()
        {
            Button = GetComponent<Button>();
            Button.onClick.AddListener(RestartLevel);
        }
        public void RestartLevel()
        {
            PlayerLevelService.CurrentLevel.OnRestart();
            gameObject.transform.parent.gameObject.SetActive(false); //This is terrible code p2, please fix
        }
    }
}