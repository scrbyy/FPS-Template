using UnityEngine;
using UnityEngine.UI;

using scrbyy.FpsTemplate.UI.MenuOpeners;

namespace scrbyy.FpsTemplate.UI.Buttons
{
    [RequireComponent(typeof(Button))]
    public class UnpauseButton : UIButton
    {
        [SerializeField] private PauseMenuOpener _pauseMenuOpener;

        protected override void OnButtonClicked()
        {
            base.OnButtonClicked();
            _pauseMenuOpener.CloseMenu();
        }
    }
}