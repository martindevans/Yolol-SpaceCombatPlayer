using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class BattleLoadingOverlay
        : MonoBehaviour
    {
        [SerializeField] private Sidonia.Scripts.Elements.OverlayMessage OverlayMessage;
        [SerializeField] private Image BackgroundImage;

        public void Hide()
        {
            OverlayMessage.Hide();
            BackgroundImage.enabled = false;
        }

        public void SetProgress(float value)
        {
            OverlayMessage.Show();
        }

        public void SetText(string message, bool error)
        {
            OverlayMessage.Show();
            OverlayMessage.SetMessage(message);
            OverlayMessage.Blink(error);
        }
    }
}
