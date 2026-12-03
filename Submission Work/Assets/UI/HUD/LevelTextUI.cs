using TMPro;
using UnityEngine;

namespace Level.UI
{
    public class LevelTextUI : MonoBehaviour
    {
        TMP_Text ObjectText;
        public void ChangeText(string Text)
        {
            if (!ObjectText) {ObjectText = GetComponent<TMP_Text>();}
            ObjectText.text = $"Level: {Text}";
        }
    }
}