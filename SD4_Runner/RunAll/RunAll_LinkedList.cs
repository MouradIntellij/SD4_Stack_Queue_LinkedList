using System.Reflection;
using SD4_Lib;


//using SD4_Lib.Exercices.ConventionnelCode;

namespace SD4_Runner
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  RunAll  —  Orchestre les démonstrations des 3 types de listes  ║
    // ║                                                                  ║
    // ║  Modules :                                                       ║
    // ║  1-3   Démonstrations SinglyLinkedList / Doubly / Circular      ║
    // ║  4     Tableau de complexités comparatif                        ║
    // ║  5-A   Exercices conventionnels (tableau/List)                  ║
    // ║  B-G   Exercices avec listes chaînées                           ║
    // ║  H-J   Comparaisons côte à côte avec métriques                 ║
    // ║  K     Benchmark complet (chrono + mémoire)                    ║
    // ║  R     Réflexion (liste des RunXxx)                             ║
    // ║  T     Tout exécuter                                             ║
    // ╚══════════════════════════════════════════════════════════════════╝

    public static class RunAll_LinkedList
    {
        private static readonly (string cle, string titre, Action action)[] _modules =
        {
            ("1", "SinglyLinkedList  — Démonstration complète",          RunSingly),
            ("2", "DoublyLinkedList  — Avantages vs simplement chaînée", RunDoubly),
            ("3", "CircularLinkedList — Rotation et circularité",         RunCircular),
            ("4", "Tableau de complexités — Tableau vs Listes",           RunTableauComplexites),
            ("5", "Conv — Inversion de tableau (O(n) O(1) espace)",      RunConvInversion),
            ("6", "Conv — Insertion au milieu (O(n) décalage)",          RunConvInsert),
            ("7", "Conv — Suppression au milieu (O(n) décalage)",        RunConvSupprimer),
            ("8", "Conv — Détection cycle Floyd (indices)",              RunConvCycle),
            ("9", "Conv — Josephus naïf (List, O(n²))",                  RunConvJosephus),
            ("A", "Conv — Playlist circulaire (tableau + modulo)",       RunConvPlaylist),
            ("B", "Liste — Inversion three-pointer (O(n) O(1))",         RunListeInversion),
            ("C", "Liste — Insert/Suppr au milieu (O(1) réel)",         RunListeInsert),
            ("D", "Liste — Parcours arrière (DoublyLinkedList)",         RunListeArriere),
            ("E", "Liste — Cycle Floyd sur vrais nœuds",                RunListeCycle),
            ("F", "Liste — Josephus circulaire (O(1) par op)",          RunListeJosephus),
            ("G", "Liste — Playlist circulaire avec insertions",         RunListePlaylist),
            ("H", "Comparer — Inversion conv. vs liste",                 RunCompareInversion),
            ("I", "Comparer — Josephus naïf vs circulaire",             RunCompareJosephus),
            ("J", "Comparer — Insertions massives tableau vs liste",    RunCompareInsertions),
            ("K", "Benchmark — Toutes les opérations (chrono)",         RunBenchmarkAll),
            ("R", "Réflexion — Lister les RunXxx",                      RunReflexion),
            ("T", "TOUT exécuter",                                        RunTout),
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
                    Console.WriteLine("  Choix invalide.\n");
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
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║    SD4 — Structures de données : LISTES CHAÎNÉES            ║");
            Console.WriteLine("║    Simplement | Doublement | Circulaire                      ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.ResetColor();

            foreach (var (cle, titre, _) in _modules)
            {
                ConsoleColor c = cle switch
                {
                    "1" or "2" or "3" or "4"                           => ConsoleColor.Cyan,
                    "5" or "6" or "7" or "8" or "9" or "A"            => ConsoleColor.DarkRed,
                    "B" or "C" or "D" or "E" or "F" or "G"            => ConsoleColor.Green,
                    "H" or "I" or "J"                                   => ConsoleColor.Magenta,
                    "K"                                                  => ConsoleColor.Yellow,
                    "R"                                                  => ConsoleColor.DarkCyan,
                    "T"                                                  => ConsoleColor.White,
                    _                                                    => ConsoleColor.Gray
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
            int w = 62;
            Console.WriteLine($"╔{new string('═', w)}╗");
            string tc = titre.PadLeft((w + titre.Length) / 2).PadRight(w);
            Console.WriteLine($"║{tc}║");
            Console.WriteLine($"╚{new string('═', w)}╝\n");
            Console.ResetColor();
        }

        // ══════════════════════════════════════════════════════════════════════
        // MODULES 1-3 : Démonstrations des 3 types de listes
        // ══════════════════════════════════════════════════════════════════════

        private static void RunSingly()
        {
            Console.WriteLine("  SinglyLinkedList<int> — chaque nœud : [Data|→Next]\n");
            var liste = new SinglyLinkedList<int>();

            Console.WriteLine("  ── AddFirst (insertions en tête) ──");
            BenchmarkHelper.Measure("AddFirst(10)", () => liste.AddFirst(10));
            BenchmarkHelper.Measure("AddFirst(20)", () => liste.AddFirst(20));
            BenchmarkHelper.Measure("AddFirst(30)", () => liste.AddFirst(30));
            liste.Display();

            Console.WriteLine("\n  ── AddLast (insertions en queue) ──");
            BenchmarkHelper.Measure("AddLast(5)",  () => liste.AddLast(5));
            BenchmarkHelper.Measure("AddLast(1)",  () => liste.AddLast(1));
            liste.Display();

            Console.WriteLine("\n  ── AddAfter(20, 25) ──");
            BenchmarkHelper.Measure("AddAfter(20,25)", () => liste.AddAfter(20, 25));
            liste.Display();

            Console.WriteLine("\n  ── Contains ──");
            BenchmarkHelper.Measure("Contains(25)", () => _ = liste.Contains(25));
            Console.WriteLine($"  Contains(25) = {liste.Contains(25)}");
            Console.WriteLine($"  Contains(99) = {liste.Contains(99)}");

            Console.WriteLine("\n  ── RemoveFirst ──");
            BenchmarkHelper.Measure("RemoveFirst()", () => _ = liste.RemoveFirst());
            liste.Display();

            Console.WriteLine("\n  ── RemoveLast (O(n) — doit parcourir) ──");
            BenchmarkHelper.Measure("RemoveLast()", () => _ = liste.RemoveLast());
            liste.Display();

            Console.WriteLine("\n  ── Remove(25) ──");
            BenchmarkHelper.Measure("Remove(25)", () => liste.Remove(25));
            liste.Display();

            Console.WriteLine("\n  ── Foreach (IEnumerable) ──");
            Console.Write("  Éléments : ");
            foreach (int v in liste) Console.Write(v + " ");
            Console.WriteLine();
        }

        private static void RunDoubly()
        {
            Console.WriteLine("  DoublyLinkedList<string> — chaque nœud : [Prev|Data|Next]\n");
            var liste = new DoublyLinkedList<string>();

            string[] mots = { "Alpha", "Beta", "Gamma", "Delta", "Epsilon" };
            Console.WriteLine("  ── Construction par AddLast ──");
            foreach (string m in mots)
                BenchmarkHelper.Measure($"AddLast(\"{m}\")", () => liste.AddLast(m));
            liste.Display();

            Console.WriteLine("\n  ── RemoveLast : O(1) grâce à Prev ──");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  Rappel : RemoveLast est O(n) en liste simple, O(1) ici.");
            Console.ResetColor();
            BenchmarkHelper.Measure("RemoveLast()", () => _ = liste.RemoveLast());
            liste.Display();

            Console.WriteLine("\n  ── Parcours ARRIÈRE (Prev links) ──");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  Impossible en liste simplement chaînée sans reconstruction.");
            Console.ResetColor();
            Console.Write("  Avant → Arrière : ");
            foreach (string s in liste.Reversed()) Console.Write(s + " ");
            Console.WriteLine();

            Console.WriteLine("\n  ── AddAfter + Remove (rebrancher 4 liens) ──");
            liste.AddAfter("Beta", "Beta+");
            liste.Display();
            liste.Remove("Beta+");
            liste.Display();
        }

        private static void RunCircular()
        {
            Console.WriteLine("  CircularLinkedList<string> — le dernier → pointe vers la tête.\n");
            var liste = new CircularLinkedList<string>();

            string[] joueurs = { "Alice", "Bob", "Charlie", "Diana" };
            Console.WriteLine("  ── Construction ──");
            foreach (string j in joueurs)
                liste.AddLast(j);
            liste.Display();

            Console.WriteLine("\n  ── Rotate × 6 (passe par la tête 1,5 fois) ──");
            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"  Rotate() → Current = {liste.Current}");
                liste.Rotate();
            }

            Console.WriteLine("\n  ── AddFirst / AddLast : toujours O(1) ──");
            BenchmarkHelper.Measure("AddFirst(\"Zara\")", () => liste.AddFirst("Zara"));
            BenchmarkHelper.Measure("AddLast(\"Yuri\")",  () => liste.AddLast("Yuri"));
            liste.Display();

            Console.WriteLine("\n  ── Supprimer Charlie + parcours résultant ──");
            liste.Remove("Charlie");
            liste.Display();
        }

        // ── Module 4 : Tableau de complexités ─────────────────────────────────

        private static void RunTableauComplexites()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  Complexités comparées : Tableau vs Listes chaînées\n");
            Console.ResetColor();

            string sep = new string('─', 72);
            Console.WriteLine($"  {sep}");
            Console.WriteLine($"  {"Opération",-28} {"Tableau",10} {"Singly",10} {"Doubly",10} {"Circular",10}");
            Console.WriteLine($"  {sep}");

            void Ligne(string op, string tab, string si, string do_, string ci,
                       string note = "")
            {
                Console.Write($"  {op,-28}");
                foreach ((string v, ConsoleColor c) in new[]{
                    (tab, ConsoleColor.DarkRed),
                    (si,  ConsoleColor.Green),
                    (do_, ConsoleColor.Cyan),
                    (ci,  ConsoleColor.Yellow) })
                {
                    Console.ForegroundColor = c;
                    Console.Write($" {v,10}");
                    Console.ResetColor();
                }
                if (note != "") { Console.ForegroundColor = ConsoleColor.DarkGray; Console.Write($"  ← {note}"); Console.ResetColor(); }
                Console.WriteLine();
            }

            Ligne("Accès par index [i]",    "O(1) ✓✓", "O(n) ✗",  "O(n) ✗",  "O(n) ✗",  "tableau domine");
            Ligne("Recherche valeur",        "O(n)",     "O(n)",    "O(n)",    "O(n)",    "");
            Ligne("AddFirst",                "O(n) ✗",   "O(1) ✓✓", "O(1) ✓✓", "O(1) ✓✓", "listes dominent");
            Ligne("AddLast (avec tail)",     "O(1)*",    "O(1) ✓",  "O(1) ✓",  "O(1) ✓",  "");
            Ligne("Insert au milieu",        "O(n)",     "O(n)+O(1)","O(n)+O(1)","O(n)+O(1)","rech.O(n), op O(1)");
            Ligne("RemoveFirst",             "O(n) ✗",   "O(1) ✓✓", "O(1) ✓✓", "O(1) ✓✓", "listes dominent");
            Ligne("RemoveLast",              "O(1)*",    "O(n) ✗",  "O(1) ✓✓", "O(n) ✗",  "doubly domine");
            Ligne("Suppr. au milieu",        "O(n)",     "O(n)",    "O(n)+O(1)","O(n)",    "");
            Ligne("Rotation circulaire",     "O(1)%",    "O(1)**",  "O(1)**",  "O(1) ✓✓", "circulaire native");
            Ligne("Parcours avant",          "O(n)",     "O(n)",    "O(n)",    "O(n)",    "");
            Ligne("Parcours arrière",        "O(n)",     "O(n) ✗***","O(n) ✓✓", "O(n)***", "doubly domine");
            Ligne("Mémoire / nœud",          "1 val",    "+1 ptr",  "+2 ptrs", "+1 ptr",  "");
            Console.WriteLine($"  {sep}");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  * amorti (tableau dynamique)");
            Console.WriteLine("  ** en réalisant Rotate via Next   *** reconstruction nécessaire");
            Console.ResetColor();
        }

        // ══════════════════════════════════════════════════════════════════════
        // MODULES 5-A : Exercices conventionnels
        // ══════════════════════════════════════════════════════════════════════

        private static void RunConvInversion()
        {
            var ex = new Exercices_Conventionnels_LinkedList();
            int[] tab = { 1, 2, 3, 4, 5, 6, 7, 8 };
            Console.WriteLine("  Inversion d'un tableau avec 2 indices.\n");
            Exercices_Conventionnels_LinkedList.AfficherResultat("InverserTableau", ex.InverserTableau(tab));
        }

        private static void RunConvInsert()
        {
            var ex = new Exercices_Conventionnels_LinkedList();
            int[] tab = { 10, 20, 30, 40, 50 };
            Console.WriteLine("  Insertion à l'index 2 : nécessite un nouveau tableau + décalage.\n");
            Exercices_Conventionnels_LinkedList.AfficherResultat("InsererAuMilieu(index=2, val=99)",
                ex.InsererAuMilieu(tab, 2, 99));
        }

        private static void RunConvSupprimer()
        {
            var ex = new Exercices_Conventionnels_LinkedList();
            int[] tab = { 10, 20, 30, 40, 50 };
            Console.WriteLine("  Suppression à l'index 2 : décalage de tous les éléments suivants.\n");
            Exercices_Conventionnels_LinkedList.AfficherResultat("SupprimerAuMilieu(index=2)",
                ex.SupprimerAuMilieu(tab, 2));
        }

        private static void RunConvCycle()
        {
            var ex = new Exercices_Conventionnels_LinkedList();
            int[] avecCycle  = { 1, 2, 3, 1 }; // 0→1→2→3→1 (cycle)
            int[] sansCycle  = { 1, 2, 3, -1 }; // -1 = fin
            Console.WriteLine("  Détection de cycle Floyd avec tableau next[].\n");
            Exercices_Conventionnels_LinkedList.AfficherResultat("Cycle {1,2,3,→1}", ex.DetecterCycle_Floyd(avecCycle, 0));
            Exercices_Conventionnels_LinkedList.AfficherResultat("Pas de cycle",     ex.DetecterCycle_Floyd(sansCycle, 0));
        }

        private static void RunConvJosephus()
        {
            var ex      = new Exercices_Conventionnels_LinkedList();
            var pers    = new[] { "Alice", "Bob", "Charlie", "Diana", "Eve", "Frank" };
            Console.WriteLine("  Josephus (k=3) avec List<T>.RemoveAt — O(n²).\n");
            var r = ex.Josephus_Naif(pers, 3);
            Console.WriteLine();
            Exercices_Conventionnels_LinkedList.AfficherResultat("Josephus_Naif(k=3)", r);
        }

        private static void RunConvPlaylist()
        {
            var ex       = new Exercices_Conventionnels_LinkedList();
            var chansons = new[] { "Song1", "Song2", "Song3", "Song4" };
            Console.WriteLine("  Playlist circulaire avec tableau + modulo.\n");
            Exercices_Conventionnels_LinkedList.AfficherResultat("PlaylistCirculaire(8 lectures)",
                ex.PlaylistCirculaire(chansons, 8));
        }

        // ══════════════════════════════════════════════════════════════════════
        // MODULES B-G : Exercices avec listes chaînées
        // ══════════════════════════════════════════════════════════════════════

        private static void RunListeInversion()
        {
            var ex = new Exercices_LinkedList();
            int[] tab = { 1, 2, 3, 4, 5, 6, 7, 8 };
            Console.WriteLine("  Inversion SinglyLinkedList — three-pointer O(n) O(1).\n");
            Exercices_LinkedList.AfficherResultat("InverserListe", ex.InverserListe(tab));
        }

        private static void RunListeInsert()
        {
            var ex  = new Exercices_LinkedList();
            int[] t = { 10, 20, 30, 40, 50 };
            Console.WriteLine("  Insert/Suppr au milieu : O(1) réelle après O(n) recherche.\n");
            Exercices_LinkedList.AfficherResultat("InsererEtSupprimer(après 30, val=99)",
                ex.InsererEtSupprimer(t, 30, 99));
        }

        private static void RunListeArriere()
        {
            var ex  = new Exercices_LinkedList();
            string[] vals = { "Alpha", "Beta", "Gamma", "Delta", "Epsilon" };
            Console.WriteLine("  Parcours arrière DoublyLinkedList — impossible en Singly.\n");
            Exercices_LinkedList.AfficherResultat("ParcoursArriere", ex.ParcoursArriere(vals));
        }

        private static void RunListeCycle()
        {
            var ex = new Exercices_LinkedList();
            Console.WriteLine("  Floyd sur vrais nœuds SinglyNode<T>.\n");
            Exercices_LinkedList.AfficherResultat("FloydReel(n=10, cycle=true)",  ex.DetecterCycle_Floyd_Reel(10, true));
            Exercices_LinkedList.AfficherResultat("FloydReel(n=10, cycle=false)", ex.DetecterCycle_Floyd_Reel(10, false));
        }

        private static void RunListeJosephus()
        {
            var ex   = new Exercices_LinkedList();
            var pers = new[] { "Alice", "Bob", "Charlie", "Diana", "Eve", "Frank" };
            Console.WriteLine("  Josephus CircularLinkedList — Rotate O(1), élimination O(1).\n");
            var r = ex.Josephus_Circulaire(pers, 3);
            Console.WriteLine();
            Exercices_LinkedList.AfficherResultat("Josephus_Circulaire(k=3)", r);
        }

        private static void RunListePlaylist()
        {
            var ex       = new Exercices_LinkedList();
            var chansons = new[] { "Song1", "Song2", "Song3", "Song4" };
            Console.WriteLine("  Playlist circulaire avec insertions dynamiques.\n");
            Exercices_LinkedList.AfficherResultat("PlaylistCirculaire(8 lectures)",
                ex.PlaylistCirculaire(chansons, 8));
        }

        // ══════════════════════════════════════════════════════════════════════
        // MODULES H-J : Comparaisons
        // ══════════════════════════════════════════════════════════════════════

        private static void RunCompareInversion()
        {
            var conv  = new Exercices_Conventionnels_LinkedList();
            var liste = new Exercices_LinkedList();
            int n     = 10_000;
            int[] tab = Enumerable.Range(1, n).ToArray();
            Console.WriteLine($"  Inversion de {n} éléments.\n");
            BenchmarkHelper.Compare(
                "Conv.  InverserTableau (2 indices, O(1) espace)",
                () => conv.InverserTableau(tab),
                "Liste  InverserListe (three-pointer, O(1) espace)",
                () => liste.InverserListe(tab));
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\n  Note : le tableau est souvent plus rapide ici car :");
            Console.WriteLine("  1. Localité du cache (données contigues en mémoire).");
            Console.WriteLine("  2. Pas de déréférencement de pointeurs.");
            Console.WriteLine("  → La liste chaînée brille pour les insertions, pas le scan.");
            Console.ResetColor();
        }

        private static void RunCompareJosephus()
        {
            var conv  = new Exercices_Conventionnels_LinkedList();
            var liste = new Exercices_LinkedList();
            int n     = 50;
            var pers  = Enumerable.Range(1, n).Select(i => $"P{i:00}").ToArray();
            Console.WriteLine($"  Josephus avec {n} personnes, k=7.\n");
            BenchmarkHelper.Compare(
                $"Conv.  Josephus_Naif    (List, O(n²))",
                () => conv.Josephus_Naif(pers, 7),
                $"Liste  Josephus_Circ    (Circular, O(1)/op)",
                () => liste.Josephus_Circulaire(pers, 7));
        }

        private static void RunCompareInsertions()
        {
            int n = 5_000;
            Console.WriteLine($"  {n} insertions EN TÊTE.\n");
            BenchmarkHelper.Compare(
                $"Conv.  List<int>.Insert(0,…) × {n}  [O(n²)]",
                () => { var l = new List<int>(); for (int i=0;i<n;i++) l.Insert(0,i); },
                $"Liste  SinglyLinkedList.AddFirst × {n} [O(n)]",
                () => { var l = new SinglyLinkedList<int>(); for (int i=0;i<n;i++) l.AddFirst(i); });
        }

        // ══════════════════════════════════════════════════════════════════════
        // MODULE K : Benchmark complet
        // ══════════════════════════════════════════════════════════════════════

        private static void RunBenchmarkAll()
        {
            int n = 1_000;

            BenchmarkHelper.PrintHeader("SinglyLinkedList<int>");
            var sl = new SinglyLinkedList<int>();
            BenchmarkHelper.Measure($"{n}× AddFirst",   () => { for(int i=0;i<n;i++) sl.AddFirst(i); });
            BenchmarkHelper.Measure($"{n}× AddLast",    () => { for(int i=0;i<n;i++) sl.AddLast(i); });
            BenchmarkHelper.Measure($"{n}× RemoveFirst",() => { for(int i=0;i<n;i++) sl.RemoveFirst(); });
            BenchmarkHelper.Measure($"{n}× RemoveLast [O(n) chaque]", () => { for(int i=0;i<n;i++) sl.RemoveLast(); });
            BenchmarkHelper.PrintFooter();

            BenchmarkHelper.PrintHeader("DoublyLinkedList<int>");
            var dl = new DoublyLinkedList<int>();
            BenchmarkHelper.Measure($"{n}× AddFirst",   () => { for(int i=0;i<n;i++) dl.AddFirst(i); });
            BenchmarkHelper.Measure($"{n}× AddLast",    () => { for(int i=0;i<n;i++) dl.AddLast(i); });
            BenchmarkHelper.Measure($"{n}× RemoveFirst",() => { for(int i=0;i<n;i++) dl.RemoveFirst(); });
            BenchmarkHelper.Measure($"{n}× RemoveLast [O(1) chaque]", () => { for(int i=0;i<n;i++) dl.RemoveLast(); });
            BenchmarkHelper.PrintFooter();

            BenchmarkHelper.PrintHeader("CircularLinkedList<int>");
            var cl = new CircularLinkedList<int>();
            BenchmarkHelper.Measure($"{n}× AddFirst",   () => { for(int i=0;i<n;i++) cl.AddFirst(i); });
            BenchmarkHelper.Measure($"{n}× AddLast",    () => { for(int i=0;i<n;i++) cl.AddLast(i); });
            BenchmarkHelper.Measure($"{n}× Rotate",     () => { for(int i=0;i<n;i++) cl.Rotate(); });
            BenchmarkHelper.Measure($"{n}× RemoveFirst",() => { for(int i=0;i<n;i++) cl.RemoveFirst(); });
            BenchmarkHelper.PrintFooter();
        }

        // ══════════════════════════════════════════════════════════════════════
        // MODULE R / T
        // ══════════════════════════════════════════════════════════════════════

        private static void RunReflexion()
        {
            Console.WriteLine("  System.Reflection — découverte des RunXxx.\n");
            var runners = typeof(RunAll_LinkedList)
                .GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
                .Where(m => m.Name.StartsWith("Run"))
                .ToArray();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  {runners.Length} méthode(s) Run* :\n");
            Console.ResetColor();
            foreach (var m in runners)
                Console.WriteLine($"    • {m.Name,-40} → {m.ReturnType.Name}");
        }

        private static void RunTout()
        {
            var runners = typeof(RunAll_LinkedList)
                .GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
                .Where(m => m.Name.StartsWith("Run")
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
