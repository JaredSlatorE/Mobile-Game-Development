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
    };
    public static class LevelOrderService
    {
        public static LevelDataList LevelDataList;

        [RuntimeInitializeOnLoadMethod]
        private static void  OnStart()
        {
            LevelDataList = JsonUtility.FromJson<LevelDataList>(Resources.Load<TextAsset>("Levels").text);
        }

        public static LevelData GetLevelFromIndex(int index)
        {
            for (int i = 0; i < LevelDataList.Levels.Count;i++)
            {
                if (LevelDataList.Levels[i].LevelNumber == index)
                {
                    
                    return LevelDataList.Levels[i];
                }
            }
            Debug.Log("No level from index");
            return new LevelData();
        }
    }
}