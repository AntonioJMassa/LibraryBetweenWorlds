using LBW.Systems;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectController : MonoBehaviour
{
    [SerializeField] private Button backButton;
    [SerializeField] private Button startLevelButton;

    private void Awake()
    {
        if (backButton) backButton.onClick.AddListener(() => RouterMB.Instance.GoTo(LBW.Core.AppState.Title));
        if (startLevelButton) startLevelButton.onClick.AddListener(() => RouterMB.Instance.GoTo(LBW.Core.AppState.Game));
    }
}
