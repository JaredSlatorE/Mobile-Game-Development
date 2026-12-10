using Mobile;
using UnityEngine;
namespace UI.Pause
{
    public class PauseContinueButton : MonoBehaviour
    {
        public GameObject Container;
        public void OnClick()  
        {
            MobileService.instance.SetGamePauseState(false);
        }

    }
}