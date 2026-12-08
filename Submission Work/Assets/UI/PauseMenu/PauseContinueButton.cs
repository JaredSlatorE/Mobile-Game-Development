using UnityEngine;
namespace UI.Pause
{
    public class PauseContinueButton : MonoBehaviour
    {
        public void OnClick()  
        {
            Time.timeScale = 1;
            Destroy(gameObject.transform.parent.gameObject);
        }

    }
}