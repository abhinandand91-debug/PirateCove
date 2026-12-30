using UnityEngine;

namespace PirateCove.Game
{
    // The model for each symbol, in the same order as the machine's symbols
    [CreateAssetMenu(menuName = "Pirate Cove/Symbol Set")]
    public sealed class SymbolSet : ScriptableObject
    {
        [SerializeField]
        private Mesh[] models = new Mesh[0];

        public int Count
        {
            get
            {
                return models.Length;
            }
        }

        public Mesh ModelOf(int symbol)
        {
            return models[symbol];
        }

        public void Setup(Mesh[] symbolModels)
        {
            models = symbolModels;
        }
    }
}
