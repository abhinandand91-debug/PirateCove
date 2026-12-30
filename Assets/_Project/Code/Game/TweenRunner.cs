using System;
using Framework.Animation;
using UnityEngine;

namespace PirateCove.Game
{
    // Runs the framework's built-in tweens for the whole scene
    public sealed class TweenRunner : MonoBehaviour
    {
        private readonly SimpleTweenEngine engine = new SimpleTweenEngine();

        //--------- Unity Methods ------
        private void Update()
        {
            engine.Tick(Time.deltaTime, Time.unscaledDeltaTime);
        }

        //--------- Unity Methods ------

        public IStepHandle Play(float duration, AnimationEase ease, Action<float> onUpdate, Action onComplete = null)
        {
            return engine.Start(new TweenRequest(duration, 0f, ease, 1, AnimationLoop.Restart, false, onUpdate, onComplete));
        }

        // Repeats until it is cancelled
        public IStepHandle Loop(float duration, AnimationEase ease, AnimationLoop mode, Action<float> onUpdate)
        {
            return engine.Start(new TweenRequest(duration, 0f, ease, -1, mode, false, onUpdate, null));
        }
    }
}
