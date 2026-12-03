using System;
using System.Collections.Generic;
using Player.Level;
using UnityEditor;
using UnityEngine;

namespace Level.Loading
{
    [Serializable]
    public struct LevelData
    {
        public string LevelName;
        public int LevelNumber;
        public string LevelPrefab;

        public bool HideInLevelScreen;

        public LevelData(string Name,int Number, string Prefab, bool Hide)
        {
            LevelNumber = Number;
            LevelPrefab = Prefab;
            HideInLevelScreen = Hide;
            LevelName = Name;
        }
    }
    [Serializable]
    public class LevelDataList
    {
        public List<LevelData> Levels = new List<LevelData>();
    }
}