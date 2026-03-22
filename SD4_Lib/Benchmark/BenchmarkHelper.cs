using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SD4_Lib
{
    // ╔═════════════════════════════════════════════════════════════════╗
    // ║  BenchmarkHelper  —  Mesure la complexité temporelle et         ║
    // ║  spatiale des algorithmes.                                      ║
    // ║                                                                 ║
    // ║  Complexité temporelle  : combien de TEMPS prend une opération? ║
    // ║  Complexité spatiale    : combien de MÉMOIRE utilise-t-elle ?   ║
    // ║                                                                 ║
    // ║  Outil : Stopwatch (.NET) mesure en nanosecondes.               ║
    // ║          GC.GetTotalMemory mesure les octets alloués sur le tas.║
    // ║                                                                 ║
    // ║  Important : ces mesures sont indicatives. Les fluctuations     ║
    // ║  du GC, du JIT et de l'OS influencent les résultats.           ║
    // ╚════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Utilitaire de mesure de performance pour comparer les algorithmes.
    /// Mesure le temps d'exécution et la mémoire consommée.
    /// </summary>
    public static class BenchmarkHelper
    {
        // ── Mesure complète ───────────────────────────────────────────────────

        /// <summary>
        /// Exécute une action et mesure son temps + sa consommation mémoire.
        /// Affiche un rapport formaté dans la console.
        /// </summary>
        /// <param name="label">Nom de l'opération mesurée (affiché dans le rapport).</param>
        /// <param name="action">Opération à mesurer (lambda ou méthode).</param>
        public static void Measure(string label, Action action)
        {
            // ── 1. Forcer le GC avant la mesure ──────────────────────────────
            // On nettoie la mémoire AVANT pour obtenir une mesure propre.
            // Sans cette étape, des objets d'une mesure précédente fausseraient les résultats.
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            // ── 2. Capturer la mémoire AVANT l'exécution ─────────────────────
            long memAvant = GC.GetTotalMemory(false); // false = ne pas forcer un GC maintenant

            // ── 3. Mesurer le temps avec Stopwatch ────────────────────────────
            // Stopwatch utilise le compteur haute-résolution du processeur (nanosecondes).
            var chrono = Stopwatch.StartNew();

            action(); // ← EXÉCUTION DE L'ALGORITHME MESURÉ

            chrono.Stop();

            // ── 4. Capturer la mémoire APRÈS l'exécution ─────────────────────
            long memApres = GC.GetTotalMemory(false);
            long memDelta  = memApres - memAvant; // Octets alloués par l'action

            // ── 5. Affichage du rapport ───────────────────────────────────────
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"  ⏱  {label,-45}");
            Console.ResetColor();

            // Temps : affiche en µs (microsecond) pour rester lisible
            double microseconds = chrono.Elapsed.TotalMicroseconds;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($" {microseconds,10:F2} µs");
            Console.ResetColor();

            // Mémoire
            Console.ForegroundColor = ConsoleColor.Green;
            string memStr = memDelta >= 0
                ? $"+{FormatOctets(memDelta)}"
                : $"-{FormatOctets(-memDelta)}";
            Console.WriteLine($"  {memStr,12}");
            Console.ResetColor();
        }

        /// <summary>
        /// Affiche l'en-tête du tableau de benchmark.
        /// </summary>
        public static void PrintHeader(string titre)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"┌── Benchmark : {titre}");
            Console.WriteLine($"│   {"Opération",-45} {"Temps",10}   {"Mémoire",12}");
            Console.WriteLine($"│   {new string('─', 72)}");
            Console.ResetColor();
        }

        /// <summary>
        /// Affiche un séparateur de section.
        /// </summary>
        public static void PrintFooter()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"└── {new string('─', 72)}");
            Console.ResetColor();
        }

        // ── Comparaison côte à côte ───────────────────────────────────────────

        /// <summary>
        /// Compare deux implémentations (conventionnelle vs pile) et affiche le résultat.
        /// </summary>
        public static void Compare(
            string labelConv,  Action actionConv,
            string labelStack, Action actionStack)
        {
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();

            long  memC1  = GC.GetTotalMemory(false);
            var   swC    = Stopwatch.StartNew();
            actionConv();
            swC.Stop();
            long  memC2  = GC.GetTotalMemory(false);

            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();

            long  memS1  = GC.GetTotalMemory(false);
            var   swS    = Stopwatch.StartNew();
            actionStack();
            swS.Stop();
            long  memS2  = GC.GetTotalMemory(false);

            double tC = swC.Elapsed.TotalMicroseconds;
            double tS = swS.Elapsed.TotalMicroseconds;
            long   mC = memC2 - memC1;
            long   mS = memS2 - memS1;

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("┌── Comparaison conventionnel vs pile");
            Console.ResetColor();

            PrintLigne(labelConv,  tC, mC, ConsoleColor.DarkRed);
            PrintLigne(labelStack, tS, mS, ConsoleColor.DarkGreen);

            // Facteur de différence
            if (tC > 0 && tS > 0)
            {
                double ratio = tC / tS;
                Console.ForegroundColor = ConsoleColor.Gray;
                string msg = ratio >= 1
                    ? $"└── La pile est {ratio:F1}× plus rapide."
                    : $"└── Le code conv. est {(1.0/ratio):F1}× plus rapide.";
                Console.WriteLine(msg);
                Console.ResetColor();
            }
        }

        // ── Helpers privés ────────────────────────────────────────────────────

        private static void PrintLigne(string label, double micros, long mem, ConsoleColor c)
        {
            Console.ForegroundColor = c;
            string memStr = mem >= 0 ? $"+{FormatOctets(mem)}" : $"-{FormatOctets(-mem)}";
            Console.WriteLine($"  {label,-45} {micros,10:F2} µs  {memStr,12}");
            Console.ResetColor();
        }

        /// <summary>Formate un nombre d'octets en B, Ko ou Mo.</summary>
        private static string FormatOctets(long octets)
        {
            if (octets < 1024)       return $"{octets} B";
            if (octets < 1024 * 1024) return $"{octets / 1024.0:F1} Ko";
            return $"{octets / (1024.0 * 1024):F2} Mo";
        }
    }
}
