using Game.State;
using Player.Level;
using UnityEngine;

namespace Level.Loading
{
    public class LevelLoader : MonoBehaviour
    {
        public int DebugLevelToLoad = 1;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            try
            {
                PlayerLevelService.Instance.LoadLevelFromIndex(GameStateService.SELECTED_LEVEL);
            }
            catch
            {
                PlayerLevelService.Instance.LoadLevelFromIndex(DebugLevelToLoad);
            }
        }
    }
}