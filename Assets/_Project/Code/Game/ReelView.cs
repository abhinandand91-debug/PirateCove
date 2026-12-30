using System;
using Framework.Animation;
using PirateCove.Core;
using UnityEngine;

namespace PirateCove.Game
{
    // One turning drum. A few symbol views circle past the window and take the next symbol of the strip as they go.
    public sealed class ReelView : MonoBehaviour
    {
        public const float DrumRadius = 4.5f;
        public const float RowHeight = 1.45f;

        // Rows above the window that are kept filled
        private const int RowsAbove = 1;
        private const int MiddleRow = 1;
        // How far from the middle row a symbol can be and still show in the window
        private const float VisibleRows = 1.85f;
        private const float Speed = 24f;
        private const float StartTime = 0.35f;
        private const float StopTime = 0.45f;
        // How steep the back ease is at its fast end, so the reel's speed never jumps
        private const float BackEaseSlope = 4.70158f;
        private const float StartTravel = Speed * StartTime / BackEaseSlope;
        private const float StopTravel = Speed * StopTime / BackEaseSlope;

        [SerializeField]
        private SymbolView[] views = new SymbolView[0];
        [SerializeField]
        private TweenRunner tweens;
        [SerializeField]
        private SymbolSet symbols;

        private int[] strip;
        private int chestSymbol;
        private int[] shownIndex;
        private float position;
        private int targetStop;
        private float phaseFrom;
        private float phaseTravel;
        private float steadyTravel;
        private Action landed;
        private Action<float> movePhase;
        private Action startSteady;
        private Action startStopping;
        private Action finish;

        public bool IsMoving { get; private set; }

        //--------- Unity Methods ------
        private void Awake()
        {
            movePhase = MovePhase;
            startSteady = StartSteady;
            startStopping = StartStopping;
            finish = Finish;
        }

        //--------- Unity Methods ------

        public void Setup(SymbolView[] symbolViews, TweenRunner tweenRunner, SymbolSet symbolSet)
        {
            views = symbolViews;
            tweens = tweenRunner;
            symbols = symbolSet;
        }

        public void Load(int[] reelStrip, int chest, int stop)
        {
            strip = reelStrip;
            chestSymbol = chest;
            shownIndex = new int[views.Length];
            for (int viewIndex = 0; viewIndex < views.Length; viewIndex++)
            {
                shownIndex[viewIndex] = int.MinValue;
                views[viewIndex].ResetPose();
            }

            SetPosition(stop);
        }

        // Turns for at least steadyTime at full speed and lands exactly on stop
        public void Spin(int stop, float steadyTime, Action onLanded)
        {
            IsMoving = true;
            targetStop = stop;
            landed = onLanded;
            float edges = StartTravel + StopTravel;
            steadyTravel = ReelMath.TravelTo(position, stop, strip.Length, edges + steadyTime * Speed) - edges;
            StartPhase(StartTravel, StartTime, AnimationEase.InBack, startSteady);
        }

        // The view showing a row of the window, once the reel has landed
        public SymbolView ViewAt(int row)
        {
            return views[ReelMath.Wrap(Mathf.RoundToInt(position) + row, views.Length)];
        }

        private void StartSteady()
        {
            StartPhase(steadyTravel, steadyTravel / Speed, AnimationEase.Linear, startStopping);
        }

        private void StartStopping()
        {
            StartPhase(StopTravel, StopTime, AnimationEase.OutBack, finish);
        }

        private void StartPhase(float travel, float duration, AnimationEase ease, Action next)
        {
            phaseFrom = position;
            phaseTravel = travel;
            tweens.Play(duration, ease, movePhase, next);
        }

        private void MovePhase(float progress)
        {
            SetPosition(phaseFrom - phaseTravel * progress);
        }

        private void Finish()
        {
            SetPosition(targetStop);
            IsMoving = false;
            landed?.Invoke();
        }

        private void SetPosition(float newPosition)
        {
            position = newPosition;
            int first = Mathf.FloorToInt(position) - RowsAbove;
            for (int offset = 0; offset < views.Length; offset++)
            {
                int stripIndex = first + offset;
                int viewIndex = ReelMath.Wrap(stripIndex, views.Length);
                float row = stripIndex - position;
                Place(views[viewIndex].transform, row);
                views[viewIndex].SetVisible(Mathf.Abs(row - MiddleRow) < VisibleRows);
                ShowSymbol(viewIndex, ReelMath.Wrap(stripIndex, strip.Length));
            }
        }

        private void ShowSymbol(int viewIndex, int stripIndex)
        {
            if (shownIndex[viewIndex] == stripIndex)
            {
                return;
            }

            shownIndex[viewIndex] = stripIndex;
            int symbol = strip[stripIndex];
            views[viewIndex].Show(symbol, symbols.ModelOf(symbol), symbol == chestSymbol);
        }

        // Puts a view on the drum's surface; row 0 is the top of the window
        private static void Place(Transform view, float row)
        {
            float angle = (MiddleRow - row) * RowHeight / DrumRadius;
            view.localPosition = new Vector3(0f, DrumRadius * Mathf.Sin(angle), DrumRadius - DrumRadius * Mathf.Cos(angle));
            view.localRotation = Quaternion.Euler(angle * Mathf.Rad2Deg, 0f, 0f);
        }
    }
}
