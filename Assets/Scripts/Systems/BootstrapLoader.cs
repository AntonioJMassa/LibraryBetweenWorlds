using LBW.Systems;
using UnityEngine;

public sealed class BootstrapLoader : MonoBehaviour
{
    private void Start()
    {
        if(RouterMB.Instance.State == LBW.Core.AppState.Boot)
        {
            RouterMB.Instance.Start();
        }
    }
}