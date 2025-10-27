using LBW.Systems;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameController : MonoBehaviour
{
    [SerializeField] private Button endButton;

    private void Awake()
    {
        if (endButton) endButton.onClick.AddListener(() => RouterMB.Instance.GoTo(LBW.Core.AppState.Results));
    }
}
