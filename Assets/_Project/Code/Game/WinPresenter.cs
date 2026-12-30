using System;
using System.Collections.Generic;
using Framework.Animation;
using SlotKit;
using UnityEngine;

namespace PirateCove.Game
{
    // Shows a win: winning symbols step forward and swing; winning chests open and throw coins
    public sealed class WinPresenter : MonoBehaviour
    {
        private const float StepTime = 0.35f;
        private const float SwingTime = 1.1f;
        private const float NormalTime = 1.6f;
        private const float ChestTime = 3.8f;
        private const float LidTime = 0.8f;
        private const int CoinsPerChest = 45;
        private static readonly Vector3 ChestMouth = new Vector3(0f, 0.3f, -0.8f);

        [SerializeField]
        private MachineView machine;
        [SerializeField]
        private HudView hud;
        [SerializeField]
        private CoinBurst coins;
        [SerializeField]
        private CameraRig cameraRig;
        [SerializeField]
        private TweenRunner tweens;

        private readonly List<SymbolView> winners = new List<SymbolView>();
        private readonly List<SymbolView> chests = new List<SymbolView>();
        private long amount;
        private bool isChestWin;
        private Action<float> stepForward;
        private Action<float> swing;
        private Action<float> openLids;
        private Action<float> wait;
        private Action finish;
        private IStepHandle stepTween;
        private IStepHandle swingTween;
        private IStepHandle lidTween;
        private IStepHandle waitTween;

        public bool IsShowing { get; private set; }

        public event Action Finished;

        //--------- Unity Methods ------
        private void Awake()
        {
            stepForward = StepForward;
            swing = Swing;
            openLids = OpenLids;
            wait = Wait;
            finish = Finish;
        }

        //--------- Unity Methods ------

        public void Setup(MachineView machineView, HudView hudView, CoinBurst coinBurst, CameraRig rig, TweenRunner tweenRunner)
        {
            machine = machineView;
            hud = hudView;
            coins = coinBurst;
            cameraRig = rig;
            tweens = tweenRunner;
        }

        public void Show(SpinOutcome outcome, int chestSymbol)
        {
            IsShowing = true;
            amount = outcome.TotalWin;
            CollectWinners(outcome, chestSymbol);
            foreach (SymbolView winner in winners)
            {
                winner.SetWinning(true);
            }

            stepTween = tweens.Play(StepTime, AnimationEase.OutBack, stepForward);
            swingTween = tweens.Loop(SwingTime, AnimationEase.Linear, AnimationLoop.Restart, swing);
            waitTween = tweens.Play(isChestWin ? ChestTime : NormalTime, AnimationEase.Linear, wait, finish);
            if (isChestWin)
            {
                OpenChests();
            }
            else
            {
                hud.CountWin(amount, NormalTime * 0.5f);
            }
        }

        // Ends the show now; the win was already paid
        public void Finish()
        {
            if (!IsShowing)
            {
                return;
            }

            stepTween.Cancel();
            swingTween.Cancel();
            waitTween.Cancel();
            lidTween?.Cancel();
            foreach (SymbolView winner in winners)
            {
                winner.ResetPose();
            }

            if (isChestWin)
            {
                cameraRig.LeanIn(false);
            }

            hud.FinishWin(amount);
            IsShowing = false;
            Finished?.Invoke();
        }

        private void CollectWinners(SpinOutcome outcome, int chestSymbol)
        {
            winners.Clear();
            chests.Clear();
            isChestWin = false;
            foreach (LineWin line in outcome.LineWins)
            {
                isChestWin |= line.Symbol == chestSymbol;
                foreach (GridPosition cell in line.Positions)
                {
                    AddWinner(machine.ViewAt(cell), line.Symbol == chestSymbol);
                }
            }
        }

        private void AddWinner(SymbolView view, bool onChestLine)
        {
            if (!winners.Contains(view))
            {
                winners.Add(view);
            }

            if (onChestLine && view.IsChest && !chests.Contains(view))
            {
                chests.Add(view);
            }
        }

        private void OpenChests()
        {
            lidTween = tweens.Play(LidTime, AnimationEase.OutBack, openLids);
            foreach (SymbolView chest in chests)
            {
                coins.Throw(chest.transform.TransformPoint(ChestMouth), CoinsPerChest);
            }

            cameraRig.LeanIn(true);
            hud.ShowBanner(amount, ChestTime * 0.6f);
        }

        private void StepForward(float progress)
        {
            foreach (SymbolView winner in winners)
            {
                winner.SetForward(progress);
            }
        }

        private void Swing(float phase)
        {
            foreach (SymbolView winner in winners)
            {
                winner.SetSwing(phase);
            }
        }

        private void OpenLids(float progress)
        {
            foreach (SymbolView chest in chests)
            {
                chest.SetLid(progress);
            }
        }

        // The wait tween only needs its end
        private static void Wait(float progress)
        {
        }
    }
}
