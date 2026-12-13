using scrbyy.FpsTemplate.UI.MenuOpeners;
using UnityEngine;
using UnityEngine.UI;

namespace scrbyy.FpsTemplate.UI.Buttons
{
    [RequireComponent(typeof(Button))]
    public class UnpauseButton : UIButton
    {
        [SerializeField] private PauseMenuOpener _pauseMenuOpener;

        protected override void OnButtonClicked()
        {
            _pauseMenuOpener.CloseMenu();
        }
    }
}