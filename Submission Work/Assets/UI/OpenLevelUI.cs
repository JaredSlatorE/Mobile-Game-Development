using UnityEngine;

public class OpenLevelUI : MonoBehaviour
{
    public GameObject CloseMenu;
    public GameObject OpenMenu;
    public void OpenCoolMenu()
    {
        CloseMenu.SetActive(false);
        OpenMenu.SetActive(true);
    }
}
