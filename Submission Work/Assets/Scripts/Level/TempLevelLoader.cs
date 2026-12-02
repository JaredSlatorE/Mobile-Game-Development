using Player.Level;
using UnityEngine;

public class TempLevelLoader : MonoBehaviour
{
    public GameObject LevelPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(PlayerLevelService.Instance);
        Debug.Log(LevelPrefab);
        try
        {
            PlayerLevelService.Instance.LoadLevel(LevelPrefab);
        }
        catch
        {
            Debug.Log("Idk man where the fuck is it erroring");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
