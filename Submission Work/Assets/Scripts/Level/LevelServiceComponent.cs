using UnityEngine;

namespace Player.Level
{
    public class LevelComponent : MonoBehaviour
    {
        //Note that this is very basic, use this for ones where you just want stuff to be default;

        public Vector3 PlayerStartPosition;

        public virtual void OnRestart() {}
    }
}