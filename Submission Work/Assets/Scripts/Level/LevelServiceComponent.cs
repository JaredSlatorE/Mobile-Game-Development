using UnityEngine;

namespace Player.Level
{
    public class LevelComponent : MonoBehaviour
    {
        //Note that this is very basic, use this for ones where you just want stuff to be default;


        public Vector3 PlayerStartPosition;

        void Start()
        {
            PlayerLevelService.Instance.SetLevelName("D");
        }
        public virtual void OnRestart()
        {
            PlayerLevelService.Instance.DestroyPlayer();
            PlayerLevelService.Instance.LoadPlayer();
        }

        public virtual void ClearLevel()
        {
            Destroy(gameObject);
        }
    }
}