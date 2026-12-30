using System;
using System.Globalization;
using Framework.Animation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PirateCove.Game
{
    // Balance, win and bet along the bottom, and the banner for a chest win
    public sealed class HudView : MonoBehaviour
    {
        private const float BannerTime = 0.5f;

        [SerializeField]
        private TMP_Text balanceText;
        [SerializeField]
        private TMP_Text winText;
        [SerializeField]
        private TMP_Text betText;
        [SerializeField]
        private TMP_Text messageText;
        [SerializeField]
        private Button betDown;
        [SerializeField]
        private Button betUp;
        [SerializeField]
        private CanvasGroup banner;
        [SerializeField]
        private TMP_Text bannerAmount;
        [SerializeField]
        private TweenRunner tweens;

        private long countTarget;
        private long shownWin = -1;
        private Action<float> countUp;
        private Action<float> growBanner;
        private IStepHandle countTween;
        private IStepHandle bannerTween;

        public event Action BetUpPressed;
        public event Action BetDownPressed;

        public string WinLabel
        {
            get
            {
                return winText.text;
            }
        }

        //--------- Unity Methods ------
        private void Awake()
        {
            countUp = CountUp;
            growBanner = GrowBanner;
            betUp.onClick.AddListener(OnBetUp);
            betDown.onClick.AddListener(OnBetDown);
            HideBanner();
        }

        private void OnDestroy()
        {
            betUp.onClick.RemoveListener(OnBetUp);
            betDown.onClick.RemoveListener(OnBetDown);
        }

        //--------- Unity Methods ------

        public void Setup(TMP_Text balance, TMP_Text win, TMP_Text bet, TMP_Text message, Button down, Button up)
        {
            balanceText = balance;
            winText = win;
            betText = bet;
            messageText = message;
            betDown = down;
            betUp = up;
        }

        public void SetupBanner(CanvasGroup bannerGroup, TMP_Text amount, TweenRunner tweenRunner)
        {
            banner = bannerGroup;
            bannerAmount = amount;
            tweens = tweenRunner;
        }

        public void SetBalance(long balance)
        {
            balanceText.text = Format(balance);
        }

        public void SetBet(long bet, bool canLower, bool canRaise)
        {
            betText.text = Format(bet);
            betDown.interactable = canLower;
            betUp.interactable = canRaise;
        }

        public void ShowMessage(string message)
        {
            messageText.text = message;
        }

        public void ClearWin()
        {
            countTween?.Cancel();
            shownWin = 0;
            winText.text = "0";
        }

        public void CountWin(long amount, float duration)
        {
            StartCount(amount, duration);
        }

        public void ShowBanner(long amount, float duration)
        {
            banner.alpha = 1f;
            bannerTween?.Cancel();
            bannerTween = tweens.Play(BannerTime, AnimationEase.OutBack, growBanner);
            StartCount(amount, duration);
        }

        // Shows the full win at once, wherever the count had got to
        public void FinishWin(long amount)
        {
            countTween?.Cancel();
            winText.text = Format(amount);
            HideBanner();
        }

        public static string Format(long credits)
        {
            return credits.ToString("N0", CultureInfo.InvariantCulture);
        }

        private void HideBanner()
        {
            bannerTween?.Cancel();
            banner.alpha = 0f;
        }

        private void StartCount(long amount, float duration)
        {
            countTween?.Cancel();
            countTarget = amount;
            shownWin = -1;
            countTween = tweens.Play(duration, AnimationEase.OutQuad, countUp);
        }

        private void CountUp(float progress)
        {
            long value = progress >= 1f ? countTarget : (long)(countTarget * (double)progress);
            if (value == shownWin)
            {
                return;
            }

            shownWin = value;
            string credits = Format(value);
            winText.text = credits;
            bannerAmount.text = credits;
        }

        private void GrowBanner(float progress)
        {
            banner.transform.localScale = Vector3.one * Mathf.LerpUnclamped(0.4f, 1f, progress);
        }

        private void OnBetUp()
        {
            BetUpPressed?.Invoke();
        }

        private void OnBetDown()
        {
            BetDownPressed?.Invoke();
        }
    }
}
