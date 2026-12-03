using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Level.Loading;
using Level.UI;
using Unity.VisualScripting;
using UnityEngine;

namespace Player.Level
{
    public enum LevelState
    {
        Won,
        Lost,
        Ongoing,
    }
    public class PlayerLevelService : MonoBehaviour
    {
        public static LevelComponent CurrentLevel;

        public GameObject PlayerPrefab;
        public GameObject HudPrefab;

        public Camera Camera; //Temporary Measure

        public static PlayerLevelService Instance {get;private set;}
        public static GameObject Player {get;private set;}
        public static GameObject HUD {get;private set;}

        public static LevelState LevelState = LevelState.Ongoing;

        public static LevelDataList LevelDataList;

        public static int CurrentLevelIndex = 0;
        //Get this, load the level
        public bool LoadLevel(LevelData Data)
        {
            if (CurrentLevel) {CurrentLevel.ClearLevel();}
            
            GameObject Prefab = Instantiate(Resources.Load<GameObject>(Data.LevelPrefab));
            CurrentLevel = Prefab.GetComponent<LevelComponent>();
            CurrentLevelIndex = Data.LevelNumber;

            if (!HUD) {LoadHUD();}
            SetLevelName(Data.LevelName);
            LoadPlayer().transform.position = CurrentLevel.PlayerStartPosition;
            return true;
        }

        public bool LoadLevelFromIndex(int index)
        {
            for (int i = 0; i < LevelDataList.Levels.Count;i++)
            {
                if (LevelDataList.Levels[i].LevelNumber == index)
                {
                    LoadLevel(LevelDataList.Levels[i]);
                    return true;
                }
            }
            Debug.Log("No level from index");
            return false;
        }

        //Get this, loads the player
        public GameObject LoadPlayer()
        {
            Player = Instantiate(PlayerPrefab);
            Player.transform.position = CurrentLevel.PlayerStartPosition;

            return Player;
        }
        public void DestroyPlayer() //Void? Like from Tower Battles?
        {
            Destroy(Player);
        }

        public GameObject LoadHUD()
        {
            HUD = Instantiate(HudPrefab);

            HUD.transform.SetParent(Camera.transform);
            return HUD;
        }

        public void SetLevelName(string Name)
        {
            HUD.GetComponentInChildren<LevelTextUI>().ChangeText(Name);
        }

        public static void SetLevelCompletionState(LevelState state)
        {
            switch (state)
            {
                case LevelState.Won:
                if (LevelState == LevelState.Lost) {return;}
                    HUD.gameObject.transform.Find("WinScreen").gameObject.SetActive(true);
                    LevelState = LevelState.Won;
                    break;
                case LevelState.Lost:
                    if (LevelState == LevelState.Won) {return;}
                    HUD.gameObject.transform.Find("LooseScreen").gameObject.SetActive(true); //This shit is terrible code, please fix later
                    LevelState = LevelState.Lost;
                    break;
                default:
                    Debug.Log("Why are you here");
                    break;
            }
        }

        private void LoadLevelsJson()
        {
            LevelDataList = JsonUtility.FromJson<LevelDataList>(Resources.Load<TextAsset>("Levels").text);
        }
        void Awake()
        {
            if (!Instance)
            {
                Instance = this;
                LoadLevelsJson();
            }
        }
    }
}