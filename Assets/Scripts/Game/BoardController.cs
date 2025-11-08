using LBW.Gameplay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class BoardController : MonoBehaviour
{
    [Header("Board")]
    [SerializeField] private int width = 8;
    [SerializeField] private int height = 9;
    [SerializeField] private RectTransform boardRoot;
    [SerializeField] private GridLayoutGroup grid; // cell size/spacing set in inspector
    [SerializeField] private TilePoolMB pool;

    [Header("UI")]
    [SerializeField] private TMPro.TMP_Text scoreText;
    [SerializeField] private TMPro.TMP_Text diceText;

    [Header("Kinds")]
    [SerializeField] private TileKind[] randomBag = new[] { TileKind.Red, TileKind.Green, TileKind.Blue, TileKind.Yellow, TileKind.Purple, TileKind.Orange };

    private TileView[,] _tiles;
    private int _score;
    private bool _busy;

    private void Start()
    {
        _tiles = new TileView[height, width];
        BuildBoard();
        UpdateScore(0);
        ShowDice(0);
    }

    void BuildBoard()
    {
        // Ensure grid has correct cell count
        for (int r = 0; r < height; r++)
        {
            for (int c = 0; c < width; c++)
            {
                SpawnAt(r, c, RandomKind());
            }
        }
        // Optionally pre-clear accidental initial matches:
        ClearInitialMatches();
    }

    TileKind RandomKind() => randomBag[Random.Range(0, randomBag.Length)];

    void SpawnAt(int r, int c, TileKind k)
    {
        var v = pool.Get(grid.transform);
        var vis = pool.GetVisual(k);
        v.name = $"Tile_{r}_{c}_{k}";
        v.Init(r, c, k, vis, OnTileClicked);
        _tiles[r, c] = v;
    }

    void OnTileClicked(TileView tile)
    {
        if (_busy) return;
        StartCoroutine(HandleTurn(tile));
    }

    IEnumerator HandleTurn(TileView clicked)
    {
        _busy = true;

        // 1) Dice roll 1..6
        int dice = Random.Range(1, 7);
        ShowDice(dice);

        // 2) BFS same-kind from clicked, limit by dice count
        var cluster = BfsSameKindLimited(clicked.Row, clicked.Col, clicked.Kind, dice);

        // Always remove at least the clicked tile. If BFS had fewer than dice, it's fine.
        if (cluster.Count == 0)
            cluster.Add((clicked.Row, clicked.Col));

        // 3) Remove selected
        RemoveSet(cluster);
        yield return CollapseAndRefill(); // gravity + fill

        // 4) Cascade: repeatedly find and clear 3+ lines; each pass = +1 chain
        int chains = 0;
        while (true)
        {
            var toClear = FindAllLineMatches3Plus();
            if (toClear.Count == 0) break;

            chains++;
            RemoveSet(toClear);
            yield return CollapseAndRefill();
        }

        // 5) Score: cascades * 10
        if (chains > 0) UpdateScore(_score + chains * 10);

        _busy = false;
    }

    void UpdateScore(int s)
    {
        _score = s;
        if (scoreText) scoreText.text = $"Score: {_score}";
    }

    void ShowDice(int d)
    {
        if (diceText) diceText.text = d > 0 ? $"Dice: {d}" : "Dice: -";
    }

    HashSet<(int r, int c)> BfsSameKindLimited(int sr, int sc, TileKind kind, int limit)
    {
        var res = new HashSet<(int, int)>();
        var q = new Queue<(int r, int c)>();
        var seen = new bool[height, width];

        q.Enqueue((sr, sc));
        seen[sr, sc] = true;

        while (q.Count > 0 && res.Count < limit)
        {
            var (r, c) = q.Dequeue();
            if (!InBounds(r, c)) continue;
            var t = _tiles[r, c];
            if (t == null || t.Kind != kind) continue;

            res.Add((r, c));

            // 4-way neighbors
            TryEnq(r - 1, c);
            TryEnq(r + 1, c);
            TryEnq(r, c - 1);
            TryEnq(r, c + 1);

            void TryEnq(int nr, int nc)
            {
                if (InBounds(nr, nc) && !seen[nr, nc])
                {
                    seen[nr, nc] = true;
                    q.Enqueue((nr, nc));
                }
            }
        }

        return res;
    }

    void RemoveSet(HashSet<(int r, int c)> set)
    {
        foreach (var (r, c) in set)
        {
            if (!InBounds(r, c)) continue;
            var v = _tiles[r, c];
            if (v == null) continue;
            v.Hide();
            pool.Recycle(v);
            _tiles[r, c] = null;
        }
    }

    IEnumerator CollapseAndRefill()
    {
        // Gravity: for each column, pack from bottom up
        for (int c = 0; c < width; c++)
        {
            int write = height - 1;
            for (int r = height - 1; r >= 0; r--)
            {
                if (_tiles[r, c] != null)
                {
                    if (write != r)
                    {
                        var v = _tiles[r, c];
                        _tiles[write, c] = v;
                        _tiles[r, c] = null;
                        v.Row = write; v.Col = c;
                        v.transform.SetSiblingIndex(write * width + c); // keeps grid visual aligned
                    }
                    write--;
                }
            }

            // Fill new at top positions [0..write]
            for (int r = write; r >= 0; r--)
                SpawnAt(r, c, RandomKind());
        }

        // Simple delay to visualize changes; replace with tween if desired
        yield return null;
    }

    HashSet<(int r, int c)> FindAllLineMatches3Plus()
    {
        var toClear = new HashSet<(int, int)>();

        // Horizontal
        for (int r = 0; r < height; r++)
        {
            int run = 1;
            for (int c = 1; c < width; c++)
            {
                if (SameKind(r, c, r, c - 1)) run++;
                else
                {
                    if (run >= 3)
                        for (int k = 0; k < run; k++) toClear.Add((r, c - 1 - k));
                    run = 1;
                }
            }
            if (run >= 3)
                for (int k = 0; k < run; k++) toClear.Add((r, width - 1 - k));
        }

        // Vertical
        for (int c = 0; c < width; c++)
        {
            int run = 1;
            for (int r = 1; r < height; r++)
            {
                if (SameKind(r, c, r - 1, c)) run++;
                else
                {
                    if (run >= 3)
                        for (int k = 0; k < run; k++) toClear.Add((r - 1 - k, c));
                    run = 1;
                }
            }
            if (run >= 3)
                for (int k = 0; k < run; k++) toClear.Add((height - 1 - k, c));
        }

        return toClear;

        bool SameKind(int r1, int c1, int r2, int c2)
        {
            if (!InBounds(r1, c1) || !InBounds(r2, c2)) return false;
            var a = _tiles[r1, c1]; var b = _tiles[r2, c2];
            return a != null && b != null && a.Kind == b.Kind;
        }
    }

    void ClearInitialMatches()
    {
        while (true)
        {
            var m = FindAllLineMatches3Plus();
            if (m.Count == 0) break;
            RemoveSet(m);
            StartCoroutine(CollapseAndRefill()); // no scoring for initial board
        }
    }

    bool InBounds(int r, int c) => r >= 0 && c >= 0 && r < height && c < width;
}
