using System;
using Framework.Animation;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PirateCove.Game
{
    // The big 3D SPIN button: pushes in when pressed, and its arrows turn while the reels do
    public sealed class SpinButton : MonoBehaviour, IPointerDownHandler
    {
        private const float PressDepth = 0.16f;
        private const float PressTime = 0.22f;
        private const float ArrowTurnTime = 0.9f;

        [SerializeField]
        private Transform cap;
        [SerializeField]
        private Transform arrows;
        [SerializeField]
        private TweenRunner tweens;

        private Action<float> moveCap;
        private Action<float> turnArrows;
        private IStepHandle pressTween;
        private IStepHandle arrowTween;

        public event Action Pressed;

        //--------- Unity Methods ------
        private void Awake()
        {
            moveCap = MoveCap;
            turnArrows = TurnArrows;
        }

        //--------- Unity Methods ------

        public void Setup(Transform capRoot, Transform arrowsRoot, TweenRunner tweenRunner)
        {
            cap = capRoot;
            arrows = arrowsRoot;
            tweens = tweenRunner;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            Press();
        }

        public void Press()
        {
            pressTween?.Cancel();
            pressTween = tweens.Play(PressTime, AnimationEase.OutQuad, moveCap);
            Pressed?.Invoke();
        }

        public void SetSpinning(bool spinning)
        {
            arrowTween?.Cancel();
            arrowTween = null;
            TurnArrows(0f);
            if (spinning)
            {
                arrowTween = tweens.Loop(ArrowTurnTime, AnimationEase.Linear, AnimationLoop.Restart, turnArrows);
            }
        }

        // In and back out again
        private void MoveCap(float progress)
        {
            cap.localPosition = new Vector3(0f, 0f, Mathf.Sin(progress * Mathf.PI) * PressDepth);
        }

        private void TurnArrows(float progress)
        {
            arrows.localRotation = Quaternion.Euler(0f, 0f, -360f * progress);
        }
    }
}
