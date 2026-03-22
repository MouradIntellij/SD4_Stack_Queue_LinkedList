using System.Reflection;
using SD4_Lib;

namespace SD4_Runner.RunAll
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  RunAll  —  Orchestre toutes les démonstrations Queue           ║
    // ║                                                                  ║
    // ║  Architecture identique à SD4_Runner.RunAll :                     ║
    // ║  • Menu interactif numéroté.                                    ║
    // ║  • Catalogue (_modules) : ajoutez un RunXxx → il apparaît.    ║
    // ║  • System.Reflection pour l'option "Tout exécuter".            ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Point d'entrée unique pour toutes les démonstrations de files.
    /// </summary>
    public static class RunAll_Queue
    {
        private static readonly (string cle, string titre, Action action)[] _modules =
        {
            ("1", "FixedQueue   — Démonstration ring buffer",          RunFixedQueue),
            ("2", "DynamicQueue — Démonstration + redimensionnement",   RunDynamicQueue),
            ("3", "Circulaire   — Visualisation de l'enroulement",     RunVisuCirculaire),
            ("4", "Conv  — File d'impression (naïf O(n) dequeue)",     RunConvImpression),
            ("5", "Conv  — BFS niveaux (naïf O(n²))",                  RunConvBFS),
            ("6", "Conv  — Hot Potato (List naïf)",                    RunConvHotPotato),
            ("7", "Conv  — Palindrome (2 indices, O(1) espace)",       RunConvPalindrome),
            ("8", "Queue — File d'impression (O(1) dequeue)",          RunQueueImpression),
            ("9", "Queue — BFS niveaux (O(n))",                        RunQueueBFS),
            ("A", "Queue — Hot Potato (rotation élégante)",            RunQueueHotPotato),
            ("B", "Queue — Palindrome (file + pile combinées)",        RunQueuePalindrome),
            ("C", "Comparaison — Impression conv. vs file",            RunCompareImpression),
            ("D", "Comparaison — BFS conv. vs file",                   RunCompareBFS),
            ("E", "Benchmark   — Toutes les opérations (chrono)",      RunBenchmarkAll),
            ("R", "Réflexion   — Lister les RunXxx",                   RunReflexion),
            ("T", "TOUT exécuter",                                      RunTout),
        };

        // ── Menu principal ─────────────────────────────────────────────────────

        public static void LancerMenu()
        {
            while (true)
            {
                AfficherMenu();
                string? saisie = Console.ReadLine()?.Trim().ToUpper();

                if (saisie == "Q") { Console.WriteLine("\n  Au revoir !\n"); break; }

                var module = Array.Find(_modules, m => m.cle == saisie);
                if (module == default)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  Choix invalide. Réessayez.\n");
                    Console.ResetColor();
                    continue;
                }

                Console.Clear();
                AfficherTitreDSection(module.titre);
                try { module.action(); }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"  Erreur : {ex.Message}");
                    Console.ResetColor();
                }
                Console.WriteLine("\n  Appuyez sur une touche pour revenir au menu...");
                Console.ReadKey(intercept: true);
                Console.Clear();
            }
        }

        // ── Affichage du menu ──────────────────────────────────────────────────

        private static void AfficherMenu()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.WriteLine("║         SD4 — Structures de données : FILES          ║");
            Console.WriteLine("║         FIFO — First In, First Out                   ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════╣");
            Console.ResetColor();

            foreach (var (cle, titre, _) in _modules)
            {
                ConsoleColor c = cle switch
                {
                    "1" or "2" or "3"               => ConsoleColor.Cyan,
                    "4" or "5" or "6" or "7"        => ConsoleColor.DarkRed,
                    "8" or "9" or "A" or "B"        => ConsoleColor.Green,
                    "C" or "D"                       => ConsoleColor.Magenta,
                    "E"                              => ConsoleColor.Yellow,
                    "R"                              => ConsoleColor.DarkCyan,
                    "T"                              => ConsoleColor.White,
                    _                                => ConsoleColor.Gray
                };
                Console.ForegroundColor = c;
                Console.WriteLine($"  [{cle}] {titre}");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  [Q] Quitter");
            Console.ResetColor();
            Console.WriteLine();
            Console.Write("  Votre choix : ");
        }

        private static void AfficherTitreDSection(string titre)
        {
            Console.ForegroundColor = ConsoleColor.White;
            int largeur = 58;
            Console.WriteLine($"╔{new string('═', largeur)}╗");
            string tc = titre.PadLeft((largeur + titre.Length) / 2).PadRight(largeur);
            Console.WriteLine($"║{tc}║");
            Console.WriteLine($"╚{new string('═', largeur)}╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        // ── Module 1 : FixedQueue ─────────────────────────────────────────────

        private static void RunFixedQueue()
        {
            Console.WriteLine("  FixedQueue<string> — capacité 5, ring buffer circulaire.\n");
            var file = new FixedQueue<string>(5);

            Console.WriteLine("  ── Enqueue A, B, C ──");
            BenchmarkHelper.Measure("Enqueue(\"A\")", () => file.Enqueue("A"));
            BenchmarkHelper.Measure("Enqueue(\"B\")", () => file.Enqueue("B"));
            BenchmarkHelper.Measure("Enqueue(\"C\")", () => file.Enqueue("C"));
            file.Display();

            Console.WriteLine("\n  ── Peek ──");
            Console.WriteLine($"  Tête = \"{file.Peek()}\" (file inchangée)");
            file.Display();

            Console.WriteLine("\n  ── Dequeue × 2 ──");
            BenchmarkHelper.Measure("Dequeue()", () => _ = file.Dequeue());
            BenchmarkHelper.Measure("Dequeue()", () => _ = file.Dequeue());
            file.Display();

            Console.WriteLine("\n  ── Enqueue D, E, F (F enroulé à l'index 0) ──");
            file.Enqueue("D");
            file.Enqueue("E");
            file.Enqueue("F"); // Devrait aller en index 0 ou 1 du tableau
            file.Display();

            Console.WriteLine("\n  ── Vider la file avec TryDequeue ──");
            while (file.TryDequeue(out string? item))
                Console.WriteLine($"  TryDequeue → \"{item}\"");

            Console.WriteLine("\n  ── Tentative de Dequeue sur file vide ──");
            try { file.Dequeue(); }
            catch (InvalidOperationException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  Exception attendue : {ex.Message}");
                Console.ResetColor();
            }
        }

        // ── Module 2 : DynamicQueue ───────────────────────────────────────────

        private static void RunDynamicQueue()
        {
            Console.WriteLine("  DynamicQueue<int> — Observez les redimensionnements.\n");
            var file = new DynamicQueue<int>();

            Console.WriteLine("  ── Enqueue de 10 entiers ──");
            for (int i = 1; i <= 10; i++)
            {
                int v = i;
                BenchmarkHelper.Measure($"Enqueue({v})", () => file.Enqueue(v));
            }
            file.Display();

            Console.WriteLine("\n  ── Dequeue de 8 éléments ──");
            for (int i = 0; i < 8; i++)
            {
                int ret = 0;
                BenchmarkHelper.Measure("Dequeue()", () => ret = file.Dequeue());
                Console.WriteLine($"  Retiré : {ret}");
            }
            file.Display();
        }

        // ── Module 3 : Visualisation circulaire ──────────────────────────────

        private static void RunVisuCirculaire()
        {
            Console.WriteLine("  Visualisation de l'enroulement dans un ring buffer.\n");
            Console.WriteLine("  Capacité = 4\n");

            var file = new FixedQueue<char>(4);

            void AfficherEtat(string action)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"  Après {action} :");
                Console.ResetColor();
                file.Display();
                Console.WriteLine();
            }

            file.Enqueue('A'); AfficherEtat("Enqueue(A)");
            file.Enqueue('B'); AfficherEtat("Enqueue(B)");
            file.Enqueue('C'); AfficherEtat("Enqueue(C)");
            file.Dequeue();    AfficherEtat("Dequeue() → A");
            file.Dequeue();    AfficherEtat("Dequeue() → B");
            file.Enqueue('D'); AfficherEtat("Enqueue(D)");
            file.Enqueue('E'); AfficherEtat("Enqueue(E)  ← E se place en index 0 !");
            file.Enqueue('F'); AfficherEtat("Enqueue(F)  ← F se place en index 1 !");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  L'enroulement permet de réutiliser les cases libérées par Dequeue.");
            Console.WriteLine("  Sans cela, on gaspillerait de la mémoire (cases du début perdues).");
            Console.ResetColor();
        }

        // ── Modules 4-7 : Conventionnel ───────────────────────────────────────

        private static void RunConvImpression()
        {
            var ex  = new Exercices_Conventionnels_Queue();
            var docs = new[] { "Rapport.pdf", "Photo.png", "Lettre.docx", "Budget.xlsx" };
            Console.WriteLine("  Simulation d'impression avec tableau + décalage.\n");
            var r = ex.SimulerImpressionNaif(docs);
            Exercices_Conventionnels_Queue.AfficherResultat("SimulerImpressionNaif", r);
        }

        private static void RunConvBFS()
        {
            var ex = new Exercices_Conventionnels_Queue();
            Console.WriteLine("  BFS avec List<int>.RemoveAt(0) — O(n²).\n");
            for (int niv = 2; niv <= 4; niv++)
            {
                var r = ex.GenererBFS_Naif(niv);
                Exercices_Conventionnels_Queue.AfficherResultat($"BFS(niveaux={niv})", r);
            }
        }

        private static void RunConvHotPotato()
        {
            var ex      = new Exercices_Conventionnels_Queue();
            var joueurs = new[] { "Alice", "Bob", "Charlie", "Diana", "Eve" };
            Console.WriteLine("  Hot Potato avec List<T> + RemoveAt.\n");
            var r = ex.HotPotato_Naif(joueurs, 3);
            Console.WriteLine();
            Exercices_Conventionnels_Queue.AfficherResultat("HotPotato_Naif (k=3)", r);
        }

        private static void RunConvPalindrome()
        {
            var ex     = new Exercices_Conventionnels_Queue();
            var mots   = new[] { "racecar", "bonjour", "level", "hello", "radar" };
            Console.WriteLine("  Palindrome avec 2 indices — O(n) temps, O(1) espace.\n");
            foreach (string m in mots)
            {
                var r = ex.EstPalindrome_Naif(m);
                Exercices_Conventionnels_Queue.AfficherResultat($"EstPalindrome(\"{m}\")", r);
            }
        }

        // ── Modules 8-B : Queue ───────────────────────────────────────────────

        private static void RunQueueImpression()
        {
            var ex   = new Exercices_Queue();
            var docs = new[] { "Rapport.pdf", "Photo.png", "Lettre.docx", "Budget.xlsx" };
            Console.WriteLine("  Simulation d'impression avec FixedQueue — Dequeue O(1).\n");
            var r = ex.SimulerImpression_Fixed(docs);
            Exercices_Queue.AfficherResultat("SimulerImpression_Fixed", r);
        }

        private static void RunQueueBFS()
        {
            var ex = new Exercices_Queue();
            Console.WriteLine("  BFS avec DynamicQueue — O(n) total.\n");
            for (int niv = 2; niv <= 4; niv++)
            {
                var r = ex.GenererBFS_Dynamic(niv);
                Exercices_Queue.AfficherResultat($"BFS_Dynamic(niveaux={niv})", r);
            }
        }

        private static void RunQueueHotPotato()
        {
            var ex      = new Exercices_Queue();
            var joueurs = new[] { "Alice", "Bob", "Charlie", "Diana", "Eve" };
            Console.WriteLine("  Hot Potato avec DynamicQueue — rotation Enqueue/Dequeue.\n");
            var r = ex.HotPotato_Dynamic(joueurs, 3);
            Console.WriteLine();
            Exercices_Queue.AfficherResultat("HotPotato_Dynamic (k=3)", r);
        }

        private static void RunQueuePalindrome()
        {
            var ex   = new Exercices_Queue();
            var mots = new[] { "racecar", "bonjour", "level", "hello", "radar" };
            Console.WriteLine("  Palindrome avec file + pile combinées — O(n) espace.\n");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  Note : cette méthode utilise plus de mémoire que la version à 2 indices.");
            Console.WriteLine("  Son intérêt est pédagogique : démontrer la combinaison de 2 structures.\n");
            Console.ResetColor();
            foreach (string m in mots)
            {
                var r = ex.EstPalindrome_FileEtPile(m);
                Exercices_Queue.AfficherResultat($"EstPalindrome_FileEtPile(\"{m}\")", r);
            }
        }

        // ── Modules C-D : Comparaisons ────────────────────────────────────────

        private static void RunCompareImpression()
        {
            var conv  = new Exercices_Conventionnels_Queue();
            var queue = new Exercices_Queue();
            var docs  = Enumerable.Range(1, 200).Select(i => $"Doc{i:000}.pdf").ToArray();
            Console.WriteLine($"  {docs.Length} documents.\n");
            BenchmarkHelper.Compare(
                "Conv.  Impression naïf (Dequeue O(n))",   () => conv.SimulerImpressionNaif(docs),
                "File   Impression fixed (Dequeue O(1))",  () => queue.SimulerImpression_Fixed(docs));
        }

        private static void RunCompareBFS()
        {
            var conv  = new Exercices_Conventionnels_Queue();
            var queue = new Exercices_Queue();
            const int NIV = 12;
            Console.WriteLine($"  Arbre binaire de {NIV} niveaux ({(1<<NIV)-1} nœuds).\n");
            BenchmarkHelper.Compare(
                $"Conv.  BFS naïf  (RemoveAt O(n))",   () => conv.GenererBFS_Naif(NIV),
                $"File   BFS queue (Dequeue O(1))",    () => queue.GenererBFS_Dynamic(NIV));
        }

        // ── Module E : Benchmark complet ─────────────────────────────────────

        private static void RunBenchmarkAll()
        {
            BenchmarkHelper.PrintHeader("FixedQueue<int> (cap=1000)");
            var fq = new FixedQueue<int>(1000);
            BenchmarkHelper.Measure("1000× Enqueue",  () => { for (int i=0;i<1000;i++) fq.Enqueue(i); });
            BenchmarkHelper.Measure("Peek",            () => _ = fq.Peek());
            BenchmarkHelper.Measure("1000× Dequeue",  () => { while(!fq.IsEmpty) fq.Dequeue(); });
            BenchmarkHelper.PrintFooter();

            BenchmarkHelper.PrintHeader("DynamicQueue<int>");
            var dq = new DynamicQueue<int>();
            BenchmarkHelper.Measure("1000× Enqueue (avec redim.)", () => { for(int i=0;i<1000;i++) dq.Enqueue(i); });
            BenchmarkHelper.Measure("1000× Dequeue (avec redim.)", () => { while(!dq.IsEmpty) dq.Dequeue(); });
            BenchmarkHelper.PrintFooter();
        }

        // ── Module R : Réflexion ──────────────────────────────────────────────

        private static void RunReflexion()
        {
            Console.WriteLine("  System.Reflection — découverte des RunXxx dans cette classe.\n");
            var methodes = typeof(RunAll_Queue)
                .GetMethods(BindingFlags.Static | BindingFlags.NonPublic);
            var runners = Array.FindAll(methodes, m => m.Name.StartsWith("Run"));
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  {runners.Length} méthode(s) Run* :\n");
            Console.ResetColor();
            foreach (var m in runners)
                Console.WriteLine($"    • {m.Name,-35} Retourne : {m.ReturnType.Name}");
        }

        // ── Module T : Tout exécuter ──────────────────────────────────────────

        private static void RunTout()
        {
            var methodes = typeof(RunAll_Queue).GetMethods(BindingFlags.Static | BindingFlags.NonPublic);
            var runners  = Array.FindAll(methodes,
                m => m.Name.StartsWith("Run")
                  && m.Name != nameof(RunTout)
                  && m.Name != nameof(RunReflexion));

            foreach (var m in runners)
            {
                AfficherTitreDSection(m.Name);
                try { m.Invoke(null, null); }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"  Erreur : {ex.InnerException?.Message ?? ex.Message}");
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }
    }
}
