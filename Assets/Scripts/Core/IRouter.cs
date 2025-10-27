using System;

namespace LBW.Core
{
    public interface IRouter
    {
        AppState State { get; }
        event Action<AppState> OnStateChanged;
        void Start();
        void GoTo(AppState state);
    }
}