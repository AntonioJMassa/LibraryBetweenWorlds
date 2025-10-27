using LBW.Systems;
using UnityEngine;
using UnityEngine.UI;

public class ResultsController : MonoBehaviour
{
    [SerializeField] private Button nextButton;
    [SerializeField] private Button retryButton;

    private void Awake()
    {
        if(nextButton) nextButton.onClick.AddListener(() => RouterMB.Instance.GoTo(LBW.Core.AppState.LevelSelect));
        if (retryButton) retryButton.onClick.AddListener(() => RouterMB.Instance.GoTo(LBW.Core.AppState.Game));
    }
}