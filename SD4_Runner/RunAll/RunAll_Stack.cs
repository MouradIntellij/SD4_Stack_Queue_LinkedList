using System.Reflection;
using SD4_Lib;

namespace SD4_Runner.RunAll
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  RunAll  —  Point d'entrée unique pour toutes les démonstrations║
    // ║                                                                 ║
    // ║  Responsabilités :                                              ║
    // ║   1. Afficher le menu interactif.                               ║
    // ║   2. Découvrir dynamiquement les méthodes "Run*" par réflexion.║
    // ║   3. Déléguer l'exécution à BenchmarkHelper pour les métriques.║
    // ║                                                                 ║
    // ║  Réflexion (System.Reflection) :                                ║
    // ║   Permet d'inspecter et d'appeler des méthodes à l'exécution   ║
    // ║   sans les connaître à la compilation. Utile ici pour lister   ║
    // ║   automatiquement toutes les démonstrations disponibles.        ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Orchestre toutes les démonstrations via un menu interactif.
    /// Le programme principal n'a qu'à appeler <see cref="LancerMenu"/>.
    /// </summary>
    public static class RunAll_Stack
    {
        // ── Catalogue des modules ──────────────────────────────────────────────

        // Chaque entrée associe une clé de menu à un titre et une action.
        private static readonly (string cle, string titre, Action action)[] _modules =
        {
            ("1", "FixedStack   — Démonstration complète",        RunFixedStack),
            ("2", "DynamicStack — Démonstration + redimensionnement", RunDynamicStack),
            ("3", "Conventionnel — Équilibre parenthèses",         RunConvEquilibre),
            ("4", "Conventionnel — Inversion de chaîne",           RunConvInverser),
            ("5", "Conventionnel — Décimal → Binaire",             RunConvBinaire),
            ("6", "Stack vs Conv — Comparaison équilibre",         RunCompareEquilibre),
            ("7", "Stack vs Conv — Comparaison inversion",         RunCompareInverser),
            ("8", "Stack vs Conv — Comparaison binaire",           RunCompareBinaire),
            ("9", "Benchmark     — Toutes les opérations (chrono)", RunBenchmarkAll),
            ("D", "Découverte par réflexion — lister les RunXxx",  RunReflexion),
            ("T", "TOUT exécuter",                                  RunTout),
        };

        // ── Menu principal ─────────────────────────────────────────────────────

        /// <summary>
        /// Affiche le menu interactif et gère la saisie de l'utilisateur.
        /// Boucle jusqu'à ce que l'utilisateur choisisse de quitter (Q).
        /// </summary>
        public static void LancerMenu()
        {
            while (true)
            {
                AfficherMenu();
                string? saisie = Console.ReadLine()?.Trim().ToUpper();

                if (saisie == "Q")
                {
                    Console.WriteLine("\n  Au revoir !\n");
                    break;
                }

                // Chercher l'action correspondant à la saisie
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

                try
                {
                    module.action(); // Exécution de la démo choisie
                }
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
            Console.WriteLine("║         SD4 — Structures de données : PILES         ║");
            Console.WriteLine("║                                                      ║");
            Console.WriteLine("║  Piles                                               ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════╣");
            Console.ResetColor();

            foreach (var (cle, titre, _) in _modules)
            {
                ConsoleColor couleur = cle switch
                {
                    "1" or "2" => ConsoleColor.Cyan,
                    "3" or "4" or "5" => ConsoleColor.DarkRed,
                    "6" or "7" or "8" => ConsoleColor.Green,
                    "9" => ConsoleColor.Yellow,
                    "D" => ConsoleColor.Magenta,
                    "T" => ConsoleColor.White,
                    _ => ConsoleColor.Gray
                };

                Console.ForegroundColor = couleur;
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
            string barre = new string('═', largeur);
            Console.WriteLine($"╔{barre}╗");
            string titreCentre = titre.PadLeft((largeur + titre.Length) / 2).PadRight(largeur);
            Console.WriteLine($"║{titreCentre}║");
            Console.WriteLine($"╚{barre}╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        // ── Module 1 : FixedStack ─────────────────────────────────────────────

        private static void RunFixedStack()
        {
            Console.WriteLine("  Création d'une FixedStack<int> de capacité 5.");
            Console.WriteLine("  Rappel : LIFO = Last In, First Out.\n");

            var pile = new FixedStack<int>(5);

            Console.WriteLine("  ── Push 10, 20, 30 ──");
            BenchmarkHelper.Measure("Push(10)", () => pile.Push(10));
            BenchmarkHelper.Measure("Push(20)", () => pile.Push(20));
            BenchmarkHelper.Measure("Push(30)", () => pile.Push(30));
            pile.Display();

            Console.WriteLine("\n  ── Peek ──");
            BenchmarkHelper.Measure("Peek()", () => _ = pile.Peek());
            Console.WriteLine($"  Sommet = {pile.Peek()} (pile inchangée)");
            pile.Display();

            Console.WriteLine("\n  ── Pop ──");
            int val = 0;
            BenchmarkHelper.Measure("Pop()", () => val = pile.Pop());
            Console.WriteLine($"  Retiré = {val}");
            pile.Display();

            Console.WriteLine("\n  ── TryPop jusqu'à vide ──");
            while (pile.TryPop(out int item))
                Console.WriteLine($"  TryPop → {item}");

            Console.WriteLine("\n  ── Tentative de Pop sur pile vide ──");
            try { pile.Pop(); }
            catch (InvalidOperationException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  Exception attendue : {ex.Message}");
                Console.ResetColor();
            }
        }

        // ── Module 2 : DynamicStack ───────────────────────────────────────────

        private static void RunDynamicStack()
        {
            Console.WriteLine("  Création d'une DynamicStack<string>.");
            Console.WriteLine("  Observez les messages de redimensionnement.\n");

            var pile = new DynamicStack<string>();

            string[] mots = { "alpha", "beta", "gamma", "delta", "epsilon",
                               "zeta",  "eta",  "theta" };

            Console.WriteLine("  ── Push de 8 éléments (redimensionnement à 4 et 8) ──");
            foreach (string mot in mots)
            {
                BenchmarkHelper.Measure($"Push(\"{mot}\")", () => pile.Push(mot));
            }

            pile.Display();

            Console.WriteLine("\n  ── Pop de 6 éléments (redimensionnement vers le bas attendu) ──");
            for (int i = 0; i < 6; i++)
            {
                string ret = "";
                BenchmarkHelper.Measure("Pop()", () => ret = pile.Pop());
                Console.WriteLine($"  Retiré : {ret}");
            }

            pile.Display();
        }

        // ── Module 3-5 : Conventionnel ────────────────────────────────────────

        private static void RunConvEquilibre()
        {
            var ex = new Exercices_Conventionnels_Stack();
            string[] tests = { "({[]})", "({[}])", "(((", "((()))" };

            Console.WriteLine("  Algorithme conventionnel (compteurs) :\n");
            foreach (string t in tests)
            {
                var r = ex.EstEquilibre(t);
                Exercices_Conventionnels_Stack.AfficherResultat($"EstEquilibre(\"{t}\")", r);
            }
        }

        private static void RunConvInverser()
        {
            var ex = new Exercices_Conventionnels_Stack();
            string[] tests = { "Bonjour", "ABCDE", "racecar" };

            Console.WriteLine("  Algorithme conventionnel :\n");
            foreach (string t in tests)
            {
                var r = ex.Inverser(t);
                Exercices_Conventionnels_Stack.AfficherResultat($"Inverser(\"{t}\")", r);
            }

            Console.WriteLine("\n  Version optimisée (StringBuilder) :\n");
            foreach (string t in tests)
            {
                var r = ex.InverserOptimise(t);
                Exercices_Conventionnels_Stack.AfficherResultat($"InverserOpt(\"{t}\")", r);
            }
        }

        private static void RunConvBinaire()
        {
            var ex = new Exercices_Conventionnels_Stack();
            int[] ns = { 0, 1, 5, 13, 255, 1024 };

            Console.WriteLine("  Algorithme conventionnel (préfixage de chaîne) :\n");
            foreach (int n in ns)
            {
                var r = ex.DecimalEnBinaire(n);
                Exercices_Conventionnels_Stack.AfficherResultat($"DecimalEnBinaire({n})", r);
            }
        }

        // ── Module 6-8 : Comparaisons ─────────────────────────────────────────

        private static void RunCompareEquilibre()
        {
            var conv = new Exercices_Conventionnels_Stack();
            var stack = new Exercices_Stack();
            string s = "({[({[({[]})}]})}";

            Console.WriteLine($"  Chaîne testée : \"{s}\"\n");
            Console.WriteLine("  Note : la version pile détecte aussi les mauvais ordres");
            Console.WriteLine("  (ex: \"{)\" → pile=false, compteurs=true)\n");

            BenchmarkHelper.Compare(
                $"Conventionnel EstEquilibre", () => conv.EstEquilibre(s),
                $"Pile          EstEquilibre", () => stack.EstEquilibre_Fixed(s)
            );
        }

        private static void RunCompareInverser()
        {
            var conv = new Exercices_Conventionnels_Stack();
            var stack = new Exercices_Stack();
            string s = new string('A', 500); // Longue chaîne pour voir la différence

            Console.WriteLine($"  Chaîne de {s.Length} caractères.\n");

            BenchmarkHelper.Compare(
                "Conventionnel Inverser (naïf O(n²))", () => conv.Inverser(s),
                "Pile + Dynamic Inverser (O(n))", () => stack.Inverser_Dynamic(s)
            );
        }

        private static void RunCompareBinaire()
        {
            var conv = new Exercices_Conventionnels_Stack();
            var stack = new Exercices_Stack();
            int n = 1_000_000;

            Console.WriteLine($"  Nombre testé : {n}\n");

            BenchmarkHelper.Compare(
                $"Conventionnel DecimalEnBinaire({n})", () => conv.DecimalEnBinaire(n),
                $"Pile          DecimalEnBinaire({n})", () => stack.DecimalEnBinaire_Fixed(n)
            );
        }

        // ── Module 9 : Benchmark complet ─────────────────────────────────────

        private static void RunBenchmarkAll()
        {
            Console.WriteLine("  Mesure de toutes les opérations de base.\n");

            // FixedStack
            BenchmarkHelper.PrintHeader("FixedStack<int> (capacité=1000)");
            var fs = new FixedStack<int>(1000);
            BenchmarkHelper.Measure("1000× Push", () => { for (int i = 0; i < 1000; i++) fs.Push(i); });
            BenchmarkHelper.Measure("Peek", () => _ = fs.Peek());
            BenchmarkHelper.Measure("1000× Pop", () => { while (!fs.IsEmpty) fs.Pop(); });
            BenchmarkHelper.PrintFooter();

            // DynamicStack
            BenchmarkHelper.PrintHeader("DynamicStack<int>");
            var ds = new DynamicStack<int>();
            BenchmarkHelper.Measure("1000× Push (avec redim.)", () => { for (int i = 0; i < 1000; i++) ds.Push(i); });
            BenchmarkHelper.Measure("1000× Pop  (avec redim.)", () => { while (!ds.IsEmpty) ds.Pop(); });
            BenchmarkHelper.PrintFooter();

            // Algorithmique
            BenchmarkHelper.PrintHeader("Exercices algorithmiques");
            var conv = new Exercices_Conventionnels_Stack();
            var stack = new Exercices_Stack();
            string s1000 = new string('(', 500) + new string(')', 500);

            BenchmarkHelper.Measure("Conv.  EstEquilibre(1000 chars)", () => conv.EstEquilibre(s1000));
            BenchmarkHelper.Measure("Pile   EstEquilibre(1000 chars)", () => stack.EstEquilibre_Fixed(s1000));
            BenchmarkHelper.Measure("Conv.  Inverser(naïf, 200 chars)", () => conv.Inverser(new string('X', 200)));
            BenchmarkHelper.Measure("Pile   Inverser(200 chars)", () => stack.Inverser_Dynamic(new string('X', 200)));
            BenchmarkHelper.PrintFooter();
        }

        // ── Module D : Réflexion ──────────────────────────────────────────────

        /// <summary>
        /// Démontre System.Reflection en listant dynamiquement toutes les
        /// méthodes "Run*" privées de cette classe sans les appeler en dur.
        ///
        /// Pourquoi la réflexion ?
        /// → Extensibilité : ajoutez un RunXxx et il apparaît automatiquement.
        /// → Principe Open/Closed : ouvert à l'extension, fermé à la modification.
        /// </summary>
        private static void RunReflexion()
        {
            Console.WriteLine("  System.Reflection — Découverte dynamique des méthodes\n");
            Console.WriteLine("  Classe inspectée : RunAll\n");

            // GetMethods : retourne toutes les méthodes selon le BindingFlags spécifié
            MethodInfo[] methodes = typeof(RunAll_Stack).GetMethods(
                BindingFlags.Static | BindingFlags.NonPublic); // Privées statiques

            // Filtrer les méthodes dont le nom commence par "Run"
            var runers = Array.FindAll(methodes, m => m.Name.StartsWith("Run"));

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  {runers.Length} méthode(s) Run* trouvées :\n");
            Console.ResetColor();

            foreach (var m in runers)
            {
                // Informations disponibles via réflexion
                Console.WriteLine($"    • {m.Name,-30} " +
                                  $"Retourne : {m.ReturnType.Name,-8}  " +
                                  $"Paramètres : {m.GetParameters().Length}");
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("  Pour appeler dynamiquement l'une d'elles :");
            Console.WriteLine("  m.Invoke(null, null);  // null car méthode statique sans paramètre");
            Console.ResetColor();
        }

        // ── Module T : Tout exécuter ──────────────────────────────────────────

        private static void RunTout()
        {
            Console.WriteLine("  Exécution de tous les modules en séquence...\n");

            // On utilise la réflexion pour appeler tous les Run* sauf RunTout et RunReflexion
            MethodInfo[] methodes = typeof(RunAll_Stack).GetMethods(
                BindingFlags.Static | BindingFlags.NonPublic);

            var runers = Array.FindAll(methodes,
                m => m.Name.StartsWith("Run")
                  && m.Name != nameof(RunTout)
                  && m.Name != nameof(RunReflexion));

            foreach (var m in runers)
            {
                AfficherTitreDSection(m.Name);
                try { m.Invoke(null, null); }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"  Erreur dans {m.Name} : {ex.InnerException?.Message ?? ex.Message}");
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }
    }
}
