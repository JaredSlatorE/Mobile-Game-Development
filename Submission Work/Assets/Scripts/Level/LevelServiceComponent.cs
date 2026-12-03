using Player.Save.Data;
using UnityEngine;

namespace Player.Level
{
    public class LevelComponent : MonoBehaviour
    {
        //Note that this is very basic, use this for ones where you just want stuff to be default;

        public string LevelName;
        public Vector3 PlayerStartPosition;

        void Start()
        {
            PlayerLevelService.Instance.SetLevelName(LevelName);
        }
        public virtual void OnRestart()
        {
            PlayerLevelService.Instance.DestroyPlayer();
            PlayerLevelService.Instance.LoadPlayer();
        }

        public virtual void ClearLevel()
        {
            PlayerLevelService.Instance.DestroyPlayer();
            Destroy(gameObject);
        }
    }
}