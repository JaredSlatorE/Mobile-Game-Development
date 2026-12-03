using Player.Level;
using UnityEngine;

namespace Level.Object
{
    public class LevelLooseArea : MonoBehaviour
    {


        void OnTriggerEnter()
        {
            PlayerLevelService.SetLevelCompletionState(LevelState.Lost);
        }
    }

}

