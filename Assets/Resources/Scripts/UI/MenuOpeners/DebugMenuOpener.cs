using Zenject;

using scrbyy.FpsTemplate.InputSystem.Interfaces;

namespace scrbyy.FpsTemplate.UI.MenuOpeners
{
    public class DebugMenuOpener : MenuOpener
    {
        [Inject] private IUIMenuProvider _uiMenuProvider;

        protected override void Unsubscribe()
        {
            _uiMenuProvider.DebugMenuToggled -= ToggleMenu;
        }

        protected override void Subscribe()
        {
            _uiMenuProvider.DebugMenuToggled += ToggleMenu;
        }
    }
}