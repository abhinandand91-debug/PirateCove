using System;
using PirateCove.Core;
using SlotKit;
using UnityEngine;

namespace PirateCove.Game
{
    // The five reels together: starts them and reports when the last one lands
    public sealed class MachineView : MonoBehaviour
    {
        private const float FirstSteadyTime = 0.5f;
        private const float SteadyTimePerReel = 0.28f;

        [SerializeField]
        private ReelView[] reels = new ReelView[0];

        private int movingReels;
        private Action reelLanded;

        public event Action AllLanded;

        //--------- Unity Methods ------
        private void Awake()
        {
            reelLanded = OnReelLanded;
        }

        //--------- Unity Methods ------

        public void Setup(ReelView[] reelViews)
        {
            reels = reelViews;
        }

        public void Load(MachineDefinition machine)
        {
            int chest = machine.SymbolIndex(PirateMachine.ChestId);
            for (int reel = 0; reel < reels.Length; reel++)
            {
                reels[reel].Load(machine.Strips[reel], chest, 0);
            }
        }

        public void Spin(int[] stops)
        {
            movingReels = reels.Length;
            for (int reel = 0; reel < reels.Length; reel++)
            {
                reels[reel].Spin(stops[reel], FirstSteadyTime + reel * SteadyTimePerReel, reelLanded);
            }
        }

        public SymbolView ViewAt(GridPosition cell)
        {
            return reels[cell.Reel].ViewAt(cell.Row);
        }

        private void OnReelLanded()
        {
            movingReels--;
            if (movingReels == 0)
            {
                AllLanded?.Invoke();
            }
        }
    }
}
