using UnityEngine;

namespace Player.Level
{
    public class PlayerLevelService : MonoBehaviour
    {
        public static GameObject CurrentLevel;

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
            Debug.Log(Prefab);
            LoadPlayer().transform.position = Prefab.GetComponent<LevelComponent>().PlayerStartPosition;
            return true;
        }

        //Get this, loads the player
        public GameObject LoadPlayer()
        {
            Player = Instantiate(PlayerPrefab);
            HUD = Instantiate(HUD);

            HUD.transform.SetParent(Camera.transform);

            return Player;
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