using LBW.Systems;
using UnityEngine;
using UnityEngine.UI;

namespace LBW.Meta
{
    public sealed class TitleController : MonoBehaviour
    {
        [SerializeField] private Button playButton;

        private void Awake()
        {
            if(playButton)
            {
                playButton.onClick.AddListener(OnPlay);
            }

            if(RouterMB.Instance == null)
            {
                var host = GameObject.Find("Router") ?? new GameObject("Router");
                host.AddComponent<RouterMB>(); 
            }
        }

        private void OnPlay()
        {
            RouterMB.Instance.GoTo(Core.AppState.LevelSelect);
            // TODO: SceneLoader.Load("LevelSelect");
        }
    }
}