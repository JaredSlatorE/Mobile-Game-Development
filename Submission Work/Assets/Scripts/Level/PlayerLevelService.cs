using System;
using Level.UI;
using UnityEngine;

namespace Player.Level
{
    public class PlayerLevelService : MonoBehaviour
    {
        public static LevelComponent CurrentLevel;

        public GameObject PlayerPrefab;
        public GameObject HudPrefab;

        public Camera Camera; //Temporary Measure

        public static PlayerLevelService Instance {get;private set;}
        public GameObject Player {get;private set;}
        public GameObject HUD {get;private set;}
        //Get this, load the level
        public bool LoadLevel(GameObject LevelPrefab)
        {
            GameObject Prefab = Instantiate(LevelPrefab);
            CurrentLevel = Prefab.GetComponent<LevelComponent>();

            LoadHUD();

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

        void Awake()
        {
            if (!Instance)
            {
                Instance = this;
            }
        }
    }
}