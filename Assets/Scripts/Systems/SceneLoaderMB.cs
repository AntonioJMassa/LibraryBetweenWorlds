using LBW.Core;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LBW.Systems
{
    [DefaultExecutionOrder(-900)]
    public class SceneLoaderMB : MonoBehaviour
    {
        [System.Serializable]
        public struct Map { public AppState state; public string sceneName; }

        [SerializeField]
        private List<Map> routes = new()
        {
            new() {state = AppState.Title, sceneName = "Title"},
            new() {state = AppState.LevelSelect, sceneName = "LevelSelect"},
            new() {state = AppState.Game, sceneName = "Game" },
            new() {state = AppState.Results, sceneName = "Results" },
        };

        private readonly Dictionary<AppState, string> _map = new();

        private void Awake()
        {
            foreach(var m in routes)
            {
                _map[m.state] = m.sceneName;
            }

            RouterMB.Instance.OnStateChanged += OnStateChanged;

            OnStateChanged(RouterMB.Instance.State);
        }

        private void OnDestroy()
        {
            if(RouterMB.Instance != null)
            {
                RouterMB.Instance.OnStateChanged -= OnStateChanged;
            }
        }

        private void OnStateChanged(AppState state)
        {
            if(_map.TryGetValue(state, out var scene) && SceneManager.GetActiveScene().name != scene)
            {
                SceneManager.LoadScene(scene);
            }
        }
    }
}