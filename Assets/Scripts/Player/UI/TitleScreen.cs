using TMPro;
using UnityEngine;

namespace Player.UI
{
    public class TitleScreen : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI title;

        public void SetTitle(string text)
        {
            this.title.text = text;
        }
    }
}
