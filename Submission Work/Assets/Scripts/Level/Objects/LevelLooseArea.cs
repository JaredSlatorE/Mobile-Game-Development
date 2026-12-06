using Player.Level;
using UnityEngine;

namespace Level.Object
{
    public class LevelLooseArea : MonoBehaviour
    {
        public LevelState LevelState;


        void OnTriggerEnter()
        {
            PlayerLevelService.SetLevelCompletionState(LevelState);
        }
    }

}

