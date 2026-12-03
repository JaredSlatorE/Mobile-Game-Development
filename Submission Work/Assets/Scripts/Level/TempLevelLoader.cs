using Player.Level;
using UnityEngine;

public class TempLevelLoader : MonoBehaviour
{
    public GameObject LevelPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        try
        {
            PlayerLevelService.Instance.LoadLevel(LevelPrefab);
        }
        catch
        {
            Debug.Log("Idk man where the fuck is it erroring"); //NVM fixed it but this errors funny
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
