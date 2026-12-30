using UnityEngine;

namespace PirateCove.Game
{
    // Throws gold coins; one particle system serves every chest
    public sealed class CoinBurst : MonoBehaviour
    {
        [SerializeField]
        private ParticleSystem coins;

        public int Alive
        {
            get
            {
                return coins.particleCount;
            }
        }

        public void Setup(ParticleSystem coinParticles)
        {
            coins = coinParticles;
        }

        public void Throw(Vector3 from, int count)
        {
            coins.transform.position = from;
            coins.Emit(count);
        }

        public void Clear()
        {
            coins.Clear();
        }
    }
}
