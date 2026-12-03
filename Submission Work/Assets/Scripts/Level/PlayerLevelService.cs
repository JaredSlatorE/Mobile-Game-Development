using System;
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
        public GameObject Player {get;private set;}
        public GameObject HUD {get;private set;}

        public static LevelState LevelState = LevelState.Ongoing;
        //Get this, load the level
        public bool LoadLevel(GameObject LevelPrefab)
        {
            if (CurrentLevel) {CurrentLevel.ClearLevel();}
            GameObject Prefab = Instantiate(LevelPrefab);
            CurrentLevel = Prefab.GetComponent<LevelComponent>();

            if (!HUD) {LoadHUD();}

            LoadPlayer().transform.position = CurrentLevel.PlayerStartPosition;
            return true;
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
                    Debug.Log("Congratulations, you won!");
                    break;
                case LevelState.Lost:
                    Instance.HUD.gameObject.transform.Find("LooseScreen").gameObject.SetActive(true); //This shit is terrible code, please fix later
                    break;
                default:
                    Debug.Log("Why are you here");
                    break;
            }
        }

        void Awake()
        {
            if (!Instance)
            {
                Instance = this;
            }
        }
    }
}