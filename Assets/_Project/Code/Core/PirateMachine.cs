using SlotKit;

namespace PirateCove.Core
{
    // The Pirate Cove machine: 5 x 3, 20 lines, wilds on the middle reels, about 95.7% return to player
    public static class PirateMachine
    {
        public const string ChestId = "chest";

        public static MachineDefinition Create()
        {
            return new MachineDefinition
            {
                Name = "Pirate Cove",
                Reels = 5,
                Rows = 3,
                Symbols = new[]
                {
                    Regular(ChestId, 59, 237, 1185),
                    Regular("seven", 37, 133, 592),
                    Regular("skull", 24, 81, 326),
                    Regular("compass", 18, 59, 237),
                    Regular("anchor", 15, 47, 192),
                    Regular("bomb", 13, 41, 163),
                    Regular("ruby", 9, 27, 104),
                    Regular("emerald", 9, 27, 104),
                    new SymbolDefinition("wild", SymbolKind.Wild),
                },
                Strips = new[]
                {
                    new[] { 7, 4, 5, 0, 3, 4, 0, 6, 2, 3, 4, 2, 6, 7, 4, 2, 7, 1, 6, 7, 3, 5, 1, 0, 6, 5, 2, 6, 3, 7, 1, 5 },
                    new[] { 6, 4, 2, 1, 6, 3, 2, 8, 0, 7, 2, 5, 1, 4, 0, 7, 6, 8, 7, 3, 6, 5, 7, 4, 5, 3, 4, 2, 0, 3, 1, 6, 5, 7 },
                    new[] { 3, 7, 6, 2, 5, 1, 7, 4, 5, 3, 7, 4, 6, 8, 0, 4, 6, 3, 2, 4, 5, 0, 2, 6, 3, 7, 1, 6, 8, 7, 1, 0, 5, 2 },
                    new[] { 5, 8, 0, 6, 4, 3, 7, 1, 6, 7, 8, 4, 5, 6, 7, 3, 2, 4, 1, 5, 3, 0, 6, 7, 4, 2, 0, 7, 5, 2, 6, 1, 3, 2 },
                    new[] { 5, 4, 6, 2, 3, 0, 7, 2, 4, 7, 5, 6, 7, 2, 6, 5, 4, 3, 1, 6, 3, 1, 5, 7, 3, 2, 1, 0, 4, 6, 0, 7 },
                },
                Paylines = new[]
                {
                    new[] { 1, 1, 1, 1, 1 }, new[] { 0, 0, 0, 0, 0 }, new[] { 2, 2, 2, 2, 2 }, new[] { 0, 1, 2, 1, 0 }, new[] { 2, 1, 0, 1, 2 },
                    new[] { 0, 0, 1, 2, 2 }, new[] { 2, 2, 1, 0, 0 }, new[] { 1, 0, 0, 0, 1 }, new[] { 1, 2, 2, 2, 1 }, new[] { 1, 0, 1, 0, 1 },
                    new[] { 1, 2, 1, 2, 1 }, new[] { 0, 1, 0, 1, 0 }, new[] { 2, 1, 2, 1, 2 }, new[] { 1, 1, 0, 1, 1 }, new[] { 1, 1, 2, 1, 1 },
                    new[] { 0, 1, 1, 1, 0 }, new[] { 2, 1, 1, 1, 2 }, new[] { 0, 2, 0, 2, 0 }, new[] { 2, 0, 2, 0, 2 }, new[] { 0, 2, 2, 2, 0 },
                },
                LineBets = new[] { 1, 2, 5, 10, 25 },
                DefaultLineBetIndex = 2,
                StartBalance = 10000,
            };
        }

        // Stops that put a chest on the middle row of the first four reels (testing aid only)
        public static int[] ChestWinStops(MachineDefinition machine)
        {
            int chest = machine.SymbolIndex(ChestId);
            var stops = new int[machine.Reels];
            for (int reel = 0; reel < machine.Reels - 1; reel++)
            {
                int[] strip = machine.Strips[reel];
                stops[reel] = ReelMath.Wrap(System.Array.IndexOf(strip, chest) - 1, strip.Length);
            }

            return stops;
        }

        private static SymbolDefinition Regular(string id, int three, int four, int five)
        {
            return new SymbolDefinition(id, SymbolKind.Regular, new[] { 0, 0, 0, three, four, five });
        }
    }
}
