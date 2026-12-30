using PirateCove.Core;
using SlotKit;
using UnityEngine;

namespace PirateCove.Game
{
    // Builds the session and the spin flow, and connects them to the scene
    public sealed class GameBootstrap : MonoBehaviour
    {
        private const string ReadyMessage = "Press SPIN or the space bar";
        private const string GoodLuckMessage = "Good luck, captain!";

        [SerializeField]
        private MachineView machineView;
        [SerializeField]
        private SpinButton spinButton;
        [SerializeField]
        private HudView hud;
        [SerializeField]
        private WinPresenter winPresenter;

        private MachineDefinition machine;
        private SpinEngine engine;
        private int chestSymbol;

        public GameSession Session { get; private set; }
        public SpinFlow Flow { get; private set; }

        //--------- Unity Methods ------
        private void Awake()
        {
            machine = PirateMachine.Create();
            chestSymbol = machine.SymbolIndex(PirateMachine.ChestId);
            Session = new GameSession(machine, null);
            engine = new SpinEngine(machine, new SeededRandom());
            Flow = new SpinFlow(Session, engine, new FeaturePipeline());
        }

        private void OnEnable()
        {
            spinButton.Pressed += OnSpinPressed;
            hud.BetUpPressed += OnBetUp;
            hud.BetDownPressed += OnBetDown;
            machineView.AllLanded += OnAllLanded;
            winPresenter.Finished += OnWinShown;
            Flow.SpinStarted += OnSpinStarted;
            Flow.SpinRejected += OnSpinRejected;
            Flow.SpinPaid += OnSpinPaid;
            Flow.SpinFinished += OnSpinFinished;
            Session.Wallet.Changed += hud.SetBalance;
        }

        private void Start()
        {
            machineView.Load(machine);
            hud.SetBalance(Session.Wallet.Balance);
            hud.ClearWin();
            hud.ShowMessage(ReadyMessage);
            ShowBet(true);
        }

        private void Update()
        {
            ReadKeys();
        }

        private void OnDisable()
        {
            spinButton.Pressed -= OnSpinPressed;
            hud.BetUpPressed -= OnBetUp;
            hud.BetDownPressed -= OnBetDown;
            machineView.AllLanded -= OnAllLanded;
            winPresenter.Finished -= OnWinShown;
            Flow.SpinStarted -= OnSpinStarted;
            Flow.SpinRejected -= OnSpinRejected;
            Flow.SpinPaid -= OnSpinPaid;
            Flow.SpinFinished -= OnSpinFinished;
            Session.Wallet.Changed -= hud.SetBalance;
        }

        //--------- Unity Methods ------

        public void Setup(MachineView reels, SpinButton button, HudView hudView, WinPresenter presenter)
        {
            machineView = reels;
            spinButton = button;
            hud = hudView;
            winPresenter = presenter;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // Testing aid: the next spin lands four chests. Not in release builds.
        public void ForceChestWin()
        {
            engine.ForceNextStops(PirateMachine.ChestWinStops(machine));
        }
#endif

        private void ReadKeys()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                spinButton.Press();
            }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (Input.GetKeyDown(KeyCode.C) && Flow.State == SpinState.Idle)
            {
                ForceChestWin();
                spinButton.Press();
            }
#endif
        }

        // While a win is showing, the button ends the show and spins again
        private void OnSpinPressed()
        {
            winPresenter.Finish();
            Flow.RequestSpin();
        }

        private void OnSpinStarted(SpinContext context)
        {
            hud.ClearWin();
            hud.ShowMessage(GoodLuckMessage);
            ShowBet(false);
            spinButton.SetSpinning(true);
            machineView.Spin(context.Outcome.Stops);
        }

        private void OnSpinRejected(SpinContext context)
        {
            hud.ShowMessage(context.Rejection);
        }

        private void OnAllLanded()
        {
            spinButton.SetSpinning(false);
            Flow.ReelsStopped();
        }

        private void OnSpinPaid(SpinContext context)
        {
            if (!context.Outcome.IsWin)
            {
                Flow.PresentationDone();
                return;
            }

            hud.ShowMessage(DescribeWin(context.Outcome));
            winPresenter.Show(context.Outcome, chestSymbol);
        }

        private void OnWinShown()
        {
            Flow.PresentationDone();
        }

        private void OnSpinFinished(SpinContext context)
        {
            ShowBet(true);
            if (!context.Outcome.IsWin)
            {
                hud.ShowMessage(ReadyMessage);
            }
        }

        private void OnBetUp()
        {
            Session.Bet.Increase();
            ShowBet(true);
        }

        private void OnBetDown()
        {
            Session.Bet.Decrease();
            ShowBet(true);
        }

        private void ShowBet(bool canChange)
        {
            hud.SetBet(Session.Bet.TotalBet, canChange && !Session.Bet.IsMin, canChange && !Session.Bet.IsMax);
        }

        private string DescribeWin(SpinOutcome outcome)
        {
            LineWin best = outcome.LineWins[0];
            foreach (LineWin line in outcome.LineWins)
            {
                if (line.Amount > best.Amount)
                {
                    best = line;
                }
            }

            string lines = outcome.LineWins.Count == 1 ? "1 line" : outcome.LineWins.Count + " lines";
            return best.Count + " x " + machine.Symbols[best.Symbol].Id.ToUpperInvariant() + "   -   " + lines;
        }
    }
}
