
using UnityEngine;

public class OpenLevelSelect : MonoBehaviour
{
    public GameObject LevelSelect;
    public GameObject MenuToClose;
    public void OpenLevelSelectFunc()
    {

        
        LevelSelect.SetActive(true);
        MenuToClose.SetActive(false);
        Debug.Log(LevelSelect);
        Debug.Log(MenuToClose);
    }

}
