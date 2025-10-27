using LBW.Core;
using UnityEngine;

namespace LBW.Systems
{
    [DefaultExecutionOrder(-1000)]
    public sealed class RouterMB : MonoBehaviour
    {
        public static IRouter Instance { get; private set; }

        [SerializeField] private bool autoStart = true;
        private void Awake()
        {
            if(Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = new Router();
            DontDestroyOnLoad(gameObject);

            if(autoStart && Instance.State == AppState.Boot)
            {
                Instance.Start();
            }
        }
    }
}