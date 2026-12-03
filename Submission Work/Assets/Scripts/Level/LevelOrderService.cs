using UnityEditor;
using UnityEngine;

namespace Level.Loading
{
    public struct LevelData
    {
        public int LevelNumber;
        GameObject LevelPrefab;

        public bool HideInLevelScreen;

        public LevelData(int Number, GameObject Prefab, bool Hide)
        {
            LevelNumber = Number;
            LevelPrefab = Prefab;
            HideInLevelScreen = Hide;
        }
    }
}