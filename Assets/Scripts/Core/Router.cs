using System;

namespace LBW.Core
{
    public sealed class Router: IRouter
    {
        public AppState State { get; private set; } = AppState.Boot;

        public event Action<AppState> OnStateChanged = _ => { };

        public void Start()
        {
            GoTo(AppState.Title);
        }

        public void GoTo(AppState state)
        {
            if(State == state)
            {
                return;
            }
            State = state;
            OnStateChanged(State);
        }
    }
}