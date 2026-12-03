using Player.Level;
using UI.MainMenu;
using UnityEngine;

public class TempLevelLoader : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        try
        {
            PlayerLevelService.Instance.LoadLevelFromIndex(MainMenuService.SELECTED_LEVEL);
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
