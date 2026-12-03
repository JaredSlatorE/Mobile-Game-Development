using Level.Loading;
using UnityEngine;
using UnityEngine.Rendering;
namespace Level.UI
{
    public class LevelSelectUIManager : MonoBehaviour
    {
        public GameObject ButtonPrefab;
        public GameObject ButtonParent;

        public void Start()
        {
            CreateLevelButtons();
        }

        public void CreateLevelButtons()
        {
            for(int i = 0; i < LevelOrderService.LevelDataList.Levels.Count;i++)
            {
                LevelData ButtonData = LevelOrderService.LevelDataList.Levels[i];
                if (!ButtonData.HideInLevelScreen)
                {
                    GameObject Prefab = Instantiate(ButtonPrefab);
                    Prefab.transform.SetParent(ButtonParent.transform);
                    Prefab.transform.localScale = new Vector3(1,1,1);
                    Prefab.GetComponent<LevelUIButton>().Setup(ButtonData);
                }
            }
        }
    }
}