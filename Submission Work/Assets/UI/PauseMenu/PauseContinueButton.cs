using Mobile;
using UnityEngine;
namespace UI.Pause
{
    public class PauseContinueButton : MonoBehaviour
    {
        public GameObject Container;
        public void OnClick()  
        {
            Time.timeScale = 1;
            Container.SetActive(false);
            MobileService.instance.GamePaused = false;
        }

    }
}