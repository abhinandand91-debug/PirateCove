using NUnit.Framework;
using PirateCove.Core;
using PirateCove.Game;
using SlotKit;
using UnityEditor;
using UnityEngine;

namespace PirateCove.Tests.EditMode
{
    public sealed class PirateMachineTests
    {
        [Test]
        public void MachineDefinitionIsSound()
        {
            Assert.IsEmpty(PirateMachine.Create().Validate());
        }

        [Test]
        public void ReturnToPlayerStaysNearTheTarget()
        {
            RtpReport report = RtpSimulator.Run(PirateMachine.Create(), 1000000, 7);
            TestContext.WriteLine(report.ToString());
            Assert.That(report.Rtp, Is.InRange(94.2, 97.2));
        }

        [Test]
        public void ForcedStopsPayFourChests()
        {
            MachineDefinition machine = PirateMachine.Create();
            SpinOutcome outcome = new SpinEngine(machine, new SeededRandom(1)).Evaluate(PirateMachine.ChestWinStops(machine), 1);
            LineWin middle = outcome.LineWins.Find(win => win.Line == 0);
            Assert.AreEqual(machine.SymbolIndex(PirateMachine.ChestId), middle.Symbol);
            Assert.AreEqual(4, middle.Count);
        }

        [TestCase(5, 5, 0)]
        [TestCase(-1, 32, 31)]
        [TestCase(-64, 32, 0)]
        public void WrapStaysOnTheStrip(int value, int length, int expected)
        {
            Assert.AreEqual(expected, ReelMath.Wrap(value, length));
        }

        [Test]
        public void TravelEndsOnTheTargetAfterTheMinimum()
        {
            for (int start = 0; start < 32; start++)
            {
                for (int target = 0; target < 32; target++)
                {
                    float travel = ReelMath.TravelTo(start, target, 32, 40f);
                    Assert.That(travel, Is.InRange(40f, 72f));
                    Assert.AreEqual(target, ReelMath.Wrap(Mathf.RoundToInt(start - travel), 32));
                }
            }
        }

        [Test]
        public void EverySymbolHasAModel()
        {
            var symbols = AssetDatabase.LoadAssetAtPath<SymbolSet>("Assets/_Project/ScriptableObjects/PirateSymbols.asset");
            Assert.AreEqual(PirateMachine.Create().Symbols.Length, symbols.Count);
            for (int symbol = 0; symbol < symbols.Count; symbol++)
            {
                Assert.IsNotNull(symbols.ModelOf(symbol), "symbol " + symbol);
            }
        }

        [Test]
        public void NarrowScreensStillSeeTheFullWidth()
        {
            float wide = CameraRig.FieldOfViewFor(16f / 9f, 27f);
            float narrow = CameraRig.FieldOfViewFor(4f / 3f, 27f);
            float wideHalf = Mathf.Tan(wide * 0.5f * Mathf.Deg2Rad) * 16f / 9f;
            float narrowHalf = Mathf.Tan(narrow * 0.5f * Mathf.Deg2Rad) * 4f / 3f;
            Assert.AreEqual(wideHalf, narrowHalf, 0.001f);
        }
    }
}
