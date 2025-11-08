using LBW.Gameplay;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(RectTransform))]
public sealed class TileView : MonoBehaviour, IPointerClickHandler
{
    [Header("Layers")]
    [SerializeField] private Image bg;
    [SerializeField] private Image fg;

    public int Row { get; set; }
    public int Col { get; set; }
    public TileKind Kind { get; private set; }

    private System.Action<TileView> _onClicked;
    private Coroutine _anim;
    private TileVisual _visual;

    private void Reset()
    {
        if(!bg || !fg)
        {
            var images = GetComponentsInChildren<Image>(true);
            if(images.Length >= 2)
            {
                bg = images[0];
                fg = images[1];
            }
        }
    }

    public void Init(int row, int col, TileKind kind, TileVisual visual, System.Action<TileView> onClicked)
    {
        Row = row; Col = col; Kind = kind; _visual = visual; _onClicked = onClicked;

        if(bg)
        {
            bg.sprite = visual.background;
            bg.enabled = (visual.background != null);
        }

        switch(visual.type)
        {
            case TileVisualType.Static:
                if(_anim != null) 
                { 
                    StopCoroutine(_anim);
                    _anim = null;
                }
                if(fg)
                {
                    fg.sprite = visual.staticSprite;
                    fg.enabled = (visual.staticSprite != null);
                }
                break;

            case TileVisualType.Flipbook:
                if (fg) fg.enabled = true;
                if (_anim != null) StopCoroutine(_anim);
                _anim = StartCoroutine(PlayFlipbook(visual));
                break;
        }
    }

    public void OnPointerClick(PointerEventData _) => _onClicked?.Invoke(this);

    public void Hide()
    {
        if(_anim != null) 
        { 
            StopCoroutine(_anim);
            _anim = null;
        }
        if (fg) fg.enabled = false;
        if(bg) bg.enabled = false;
    }

    public void StopAnimation()
    {
        if(_anim != null)
        {
            StopCoroutine(_anim);
            _anim = null;
        }
    }

    public IEnumerator PlayFlipbook(TileVisual v)
    {
        if(v.frames == null)
        {
            fg.enabled = false;
            yield break;
        }

        int idx = v.randomStartFrame ? Random.Range(0, v.frames.Length) : 0;
        float delay = 1f / Mathf.Max(1, v.fps);

        while(true)
        {
            var frame = v.frames[idx];
            fg.sprite = frame;
            idx = (idx + 1) % v.frames.Length;
            yield return new WaitForSeconds(delay);
        }
    }
}