using Game.State;
using UnityEngine;

namespace Mobile
{
    public class MobileService : MonoBehaviour
    {
        public static MobileService instance;
        public void Start()
        {
            if (!instance)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                GameStateService.OnStateChanged.AddListener(OnStateChanged);
                
            }
            else { Destroy(this); }
        }

        private void OnStateChanged(GameState State)
        {
            Debug.Log("YO");
        }
    }
}