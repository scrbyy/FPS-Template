using System;

namespace scrbyy.FpsTemplate.Weapons.Guns
{
    public interface IReloadable
    {
        event Action ReloadStarted;
        event Action ReloadEnded;
        event Action ReloadCancelled;

        float ReloadDuration { get; }
    }
}