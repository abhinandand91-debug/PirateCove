using UnityEngine;

namespace PirateCove.Game
{
    // One symbol on a reel: its tile, its model and, for the chest, a lid that opens
    public sealed class SymbolView : MonoBehaviour
    {
        private const float RestDepth = -0.36f;
        private const float WinDepth = -0.75f;
        private const float WinScale = 1.18f;
        private const float RestYaw = 9f;
        private const float WinSwing = 16f;
        private const float LidOpenAngle = 108f;

        [SerializeField]
        private MeshFilter body;
        [SerializeField]
        private Transform model;
        [SerializeField]
        private Transform lid;
        [SerializeField]
        private Renderer tile;
        [SerializeField]
        private Material idleTile;
        [SerializeField]
        private Material winTile;

        public int Symbol { get; private set; } = -1;
        public bool IsChest { get; private set; }
        public float LidOpening { get; private set; }

        public void Setup(MeshFilter bodyFilter, Transform modelRoot, Transform lidPivot, Renderer tileRenderer, Material idle, Material win)
        {
            body = bodyFilter;
            model = modelRoot;
            lid = lidPivot;
            tile = tileRenderer;
            idleTile = idle;
            winTile = win;
        }

        public void Show(int symbol, Mesh mesh, bool isChest)
        {
            Symbol = symbol;
            IsChest = isChest;
            body.sharedMesh = mesh;
            lid.gameObject.SetActive(isChest);
            SetLid(0f);
        }

        // 0 at rest, 1 stepped forward out of the reel
        public void SetForward(float amount)
        {
            model.localPosition = new Vector3(0f, 0f, Mathf.LerpUnclamped(RestDepth, WinDepth, amount));
            model.localScale = Vector3.one * Mathf.LerpUnclamped(1f, WinScale, amount);
        }

        // Swings left and right; phase runs from 0 to 1 for a full swing
        public void SetSwing(float phase)
        {
            model.localRotation = Quaternion.Euler(0f, RestYaw + Mathf.Sin(phase * 2f * Mathf.PI) * WinSwing, 0f);
        }

        // 0 closed, 1 wide open
        public void SetLid(float opening)
        {
            LidOpening = opening;
            lid.localRotation = Quaternion.Euler(opening * LidOpenAngle, 0f, 0f);
        }

        public void SetWinning(bool winning)
        {
            tile.sharedMaterial = winning ? winTile : idleTile;
        }

        // Off while the symbol is behind the frame, so it cannot be seen over the top
        public void SetVisible(bool visible)
        {
            if (gameObject.activeSelf != visible)
            {
                gameObject.SetActive(visible);
            }
        }

        public void ResetPose()
        {
            SetWinning(false);
            SetForward(0f);
            SetSwing(0f);
            SetLid(0f);
        }
    }
}
