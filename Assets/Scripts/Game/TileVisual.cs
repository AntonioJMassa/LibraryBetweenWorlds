using UnityEngine;

namespace LBW.Gameplay
{
    public enum TileVisualType : byte { Static, Flipbook }

    [CreateAssetMenu(menuName = "LBW/Tile Visual", fileName = "TileVisual")]
    public sealed class TileVisual : ScriptableObject
    {
        public TileKind kind;

        [Header("Common")]
        public Sprite background;
        public TileVisualType type = TileVisualType.Static;

        [Header("Static")]
        public Sprite staticSprite;

        [Header("Flipbook")]
        public Sprite[] frames;
        [Range(1, 60)] public int fps = 12;

        public bool randomStartFrame = true;
    }
}