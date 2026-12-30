using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using PirateCove.Core;
using PirateCove.Game;
using SlotKit;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PirateCove.Tests.PlayMode
{
    // Plays the real scene. Set PIRATECOVE_SHOTS to a folder to save pictures as well.
    public sealed class PirateCoveSceneTests
    {
        private const float SpinTimeout = 8f;

        private GameBootstrap game;
        private SpinButton button;
        private MachineView machine;
        private WinPresenter presenter;
        private CoinBurst coins;
        private HudView hud;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            SceneManager.LoadScene("PirateCove");
            yield return null;
            yield return null;
            game = UnityEngine.Object.FindFirstObjectByType<GameBootstrap>();
            button = UnityEngine.Object.FindFirstObjectByType<SpinButton>();
            machine = UnityEngine.Object.FindFirstObjectByType<MachineView>();
            presenter = UnityEngine.Object.FindFirstObjectByType<WinPresenter>();
            coins = UnityEngine.Object.FindFirstObjectByType<CoinBurst>();
            hud = UnityEngine.Object.FindFirstObjectByType<HudView>();
        }

        [UnityTest]
        public IEnumerator ReelsLandOnTheDecidedSymbolsAndPayOnce()
        {
            for (int spin = 0; spin < 3; spin++)
            {
                long before = game.Session.Wallet.Balance;
                button.Press();
                SpinOutcome outcome = game.Flow.Current.Outcome;
                long expected = before - outcome.TotalBet + outcome.TotalWin;
                yield return WaitUntilNotSpinning();
                AssertWindowShows(outcome);
                yield return WaitUntilIdle();
                Assert.AreEqual(expected, game.Session.Wallet.Balance);
            }
        }

        [UnityTest]
        public IEnumerator PressingAgainWhileSpinningDoesNothing()
        {
            button.Press();
            SpinContext first = game.Flow.Current;
            long balance = game.Session.Wallet.Balance;
            yield return null;
            button.Press();
            Assert.AreSame(first, game.Flow.Current);
            Assert.AreEqual(balance, game.Session.Wallet.Balance);
        }

        [UnityTest]
        public IEnumerator ChestWinOpensTheChestsAndThrowsCoins()
        {
            yield return Shoot("1_ready");
            game.ForceChestWin();
            button.Press();
            SpinOutcome outcome = game.Flow.Current.Outcome;
            yield return new WaitForSeconds(0.9f);
            yield return Shoot("2_spinning");
            yield return WaitUntilNotSpinning();
            yield return new WaitForSeconds(0.45f);
            yield return Shoot("3_chests_opening");
            yield return new WaitForSeconds(0.65f);
            for (int reel = 0; reel < 4; reel++)
            {
                SymbolView view = machine.ViewAt(new GridPosition(reel, 1));
                Assert.IsTrue(view.IsChest);
                Assert.AreEqual(1f, view.LidOpening, 0.01f);
            }

            Assert.Greater(coins.Alive, 100);
            yield return Shoot("4_treasure");
            yield return WaitUntilIdle();
            Assert.AreEqual(HudView.Format(outcome.TotalWin), hud.WinLabel);
            Assert.AreEqual(0f, machine.ViewAt(new GridPosition(0, 1)).LidOpening);
        }

        [UnityTest]
        public IEnumerator PressingDuringAWinSkipsItAndSpinsAgain()
        {
            game.ForceChestWin();
            button.Press();
            yield return WaitUntilNotSpinning();
            Assert.IsTrue(presenter.IsShowing);
            button.Press();
            Assert.IsFalse(presenter.IsShowing);
            Assert.AreEqual(SpinState.Spinning, game.Flow.State);
        }

        [UnityTest]
        public IEnumerator SpinNeedsEnoughCredits()
        {
            game.Session.Wallet.TryDebit(game.Session.Wallet.Balance);
            button.Press();
            yield return null;
            Assert.AreEqual(SpinState.Idle, game.Flow.State);
            Assert.AreEqual(0, game.Session.Wallet.Balance);
        }

        // The pointer test the player's finger or mouse goes through
        [UnityTest]
        public IEnumerator ThePointerReachesTheSpinButton()
        {
            yield return new WaitForFixedUpdate();
            Camera camera = Camera.main;
            var pointer = new PointerEventData(EventSystem.current)
            {
                position = camera.WorldToScreenPoint(button.transform.position),
            };
            var hits = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer, hits);
            Assert.IsNotEmpty(hits);
            Assert.AreSame(button.gameObject, ExecuteEvents.GetEventHandler<IPointerDownHandler>(hits[0].gameObject));
        }

        private void AssertWindowShows(SpinOutcome outcome)
        {
            for (int reel = 0; reel < outcome.Grid.Reels; reel++)
            {
                for (int row = 0; row < outcome.Grid.Rows; row++)
                {
                    SymbolView view = machine.ViewAt(new GridPosition(reel, row));
                    Assert.AreEqual(outcome.Grid[reel, row], view.Symbol);
                    float expectedHeight = ReelView.DrumRadius * Mathf.Sin((1 - row) * ReelView.RowHeight / ReelView.DrumRadius);
                    Assert.AreEqual(expectedHeight, view.transform.localPosition.y, 0.01f);
                }
            }
        }

        private IEnumerator WaitUntilNotSpinning()
        {
            yield return WaitWhile(() => game.Flow.State == SpinState.Spinning);
        }

        private IEnumerator WaitUntilIdle()
        {
            yield return WaitWhile(() => game.Flow.State != SpinState.Idle);
        }

        private static IEnumerator WaitWhile(Func<bool> busy)
        {
            float deadline = Time.time + SpinTimeout;
            while (busy())
            {
                Assert.Less(Time.time, deadline, "the spin never finished");
                yield return null;
            }
        }

        private static IEnumerator Shoot(string name)
        {
            string folder = Environment.GetEnvironmentVariable("PIRATECOVE_SHOTS");
            if (string.IsNullOrEmpty(folder))
            {
                yield break;
            }

            Camera camera = Camera.main;
            var target = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            {
                antiAliasing = 4,
            };
            camera.targetTexture = target;
            yield return null;
            yield return null;
            camera.Render();
            RenderTexture.active = target;
            var picture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0f, 0f, target.width, target.height), 0, 0);
            File.WriteAllBytes(Path.Combine(folder, name + ".png"), picture.EncodeToPNG());
            RenderTexture.active = null;
            camera.targetTexture = null;
            UnityEngine.Object.Destroy(target);
            UnityEngine.Object.Destroy(picture);
        }
    }
}
