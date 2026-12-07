using Mono.Cecil.Cil;
using UnityEngine;

public class OpenLevelSelect : MonoBehaviour
{
    public GameObject LevelSelect;
    public GameObject MenuToClose;
    public void OpenLevelSelectFunc()
    {
        Debug.Log(LevelSelect);
        Debug.Log(MenuToClose);
        
        LevelSelect.SetActive(true);
        MenuToClose.SetActive(false);
        Debug.Log("Yo");
    }
    void Update()
    {
        Debug.Log(LevelSelect);
    }
}
