using System;
using Framework.Animation;
using UnityEngine;

namespace PirateCove.Game
{
    // Keeps the whole machine in view on any landscape screen and leans in on a chest win
    public sealed class CameraRig : MonoBehaviour
    {
        private const float DesignAspect = 16f / 9f;
        private const float LeanDistance = 0.9f;
        private const float LeanTime = 0.7f;

        [SerializeField]
        private Camera view;
        [SerializeField]
        private TweenRunner tweens;
        [SerializeField]
        private float designFieldOfView = 27f;

        private Vector3 home;
        private float lean;
        private float leanFrom;
        private float leanTo;
        private float fittedAspect;
        private Action<float> moveLean;
        private IStepHandle leanTween;

        //--------- Unity Methods ------
        private void Awake()
        {
            home = view.transform.localPosition;
            moveLean = MoveLean;
        }

        private void LateUpdate()
        {
            FitToScreen();
        }

        //--------- Unity Methods ------

        public void Setup(Camera sceneCamera, TweenRunner tweenRunner, float fieldOfView)
        {
            view = sceneCamera;
            tweens = tweenRunner;
            designFieldOfView = fieldOfView;
        }

        public void LeanIn(bool leaning)
        {
            leanTween?.Cancel();
            leanFrom = lean;
            leanTo = leaning ? 1f : 0f;
            leanTween = tweens.Play(LeanTime, AnimationEase.InOutSine, moveLean);
        }

        // Screens narrower than the design see more height instead of losing the sides
        public static float FieldOfViewFor(float aspect, float designFieldOfView)
        {
            if (aspect >= DesignAspect)
            {
                return designFieldOfView;
            }

            float halfWidth = Mathf.Tan(designFieldOfView * 0.5f * Mathf.Deg2Rad) * DesignAspect;
            return 2f * Mathf.Atan(halfWidth / aspect) * Mathf.Rad2Deg;
        }

        private void MoveLean(float progress)
        {
            lean = Mathf.Lerp(leanFrom, leanTo, progress);
            view.transform.localPosition = home + view.transform.forward * (lean * LeanDistance);
        }

        private void FitToScreen()
        {
            if (Mathf.Approximately(view.aspect, fittedAspect))
            {
                return;
            }

            fittedAspect = view.aspect;
            view.fieldOfView = FieldOfViewFor(fittedAspect, designFieldOfView);
        }
    }
}
