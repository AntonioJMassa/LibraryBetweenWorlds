using UnityEngine;
using LBW.Gameplay;
using System.Collections.Generic;


public sealed class TilePoolMB : MonoBehaviour
{
    [SerializeField] private TileView prefab;
    [SerializeField] private List<TileVisual> visuals = new();

    private readonly Dictionary<TileKind, TileVisual> _map = new();
    private readonly Stack<TileView> _pool = new();

    private void Awake()
    {
        foreach(var v in visuals)
        {
            if(v != null) _map[v.kind] = v;
        }
    }

    public TileView Get(Transform parent)
    {
        var t = _pool.Count > 0 ? _pool.Pop() : Instantiate(prefab, parent);
        t.gameObject.SetActive(true);
        return t;
    }

    public void Recycle(TileView t)
    {
        t.StopAnimation();
        t.gameObject.SetActive(false);
        t.transform.SetParent(transform, false);
        _pool.Push(t);
    }

    public TileVisual GetVisual(LBW.Gameplay.TileKind k) => _map[k];
}