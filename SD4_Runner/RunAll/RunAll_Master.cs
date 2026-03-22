using System.Reflection;
using SD4_Lib;



namespace SD4_Runner.RunAll
{

    // ╔═════════════════════════════════════════════════════════════════╗
    // ║  RunAll_Master  —  Menu PRINCIPAL de la solution SD4            ║
    // ║                                                                 ║
    // ║  Rôle : point d'entrée UNIQUE pour toutes les structures.       ║
    // ║  Il ne contient AUCUN algorithme — il délègue tout aux          ║
    // ║  sous-menus spécialisés :                                       ║
    // ║    • RunAll_Stack      → démos Pile (LIFO)                      ║
    // ║    • RunAll_Queue      → démos File (FIFO)                      ║
    // ║    • RunAll_LinkedList → démos Listes chaînées                  ║
    // ║                                                                 ║
    // ║  Analogie industrielle :                                        ║
    // ║  C'est le "Main Menu" d'une application — il sait QUI appeler,  ║
    // ║  pas CE QUE fait chaque sous-système.                           ║
    // ║  Principe : SRP (Single Responsibility) + OCP (Open/Closed) :   ║
    // ║  Pour ajouter une nouvelle structure (ex: Arbre), on ajoute     ║
    // ║  RunAll_Tree.cs et une entrée ici — on ne modifie rien d'autre. ║
    // ╚═════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Menu principal de SD4 — orchestre les trois sous-menus de structures.
    /// Program.cs appelle uniquement <see cref="LancerMenu"/>.
    /// </summary>
    public static class RunAll_Master
    {
        // ── Catalogue des modules ─────────────────────────────────────────────
        //
        // Chaque entrée = (touche, titre affiché, action à exécuter).
        // Ajouter une structure = ajouter une ligne ici + créer RunAll_Xxx.cs.
        //
        private static readonly (string Cle, string Titre, Action Action)[] _modules =
        {
        ("1", "Piles (Stack)         — LIFO · FixedStack · DynamicStack",
  
           RunAll_Stack.LancerMenu),

        ("2", "Files (Queue)         — FIFO · FixedQueue · DynamicQueue",
              RunAll_Queue.LancerMenu),

        ("3", "Listes chaînées       — Singly · Doubly · Circular",
              RunAll_LinkedList.LancerMenu),

        ("B", "Benchmark comparatif  — les 3 structures côte à côte",
              RunBenchmarkComparatif),

        ("I", "Info solution         — architecture et objectifs pédagogiques",
              RunInfoSolution),
    };

        // ── Menu principal ─────────────────────────────────────────────────────

        /// <summary>
        /// Point d'entrée appelé par Program.cs.
        /// Affiche le menu principal en boucle jusqu'à ce que l'utilisateur quitte.
        /// </summary>
        public static void LancerMenu()
        {
            Console.Clear();
            AfficherBanniere();

            while (true)
            {
                AfficherMenu();

                string? saisie = Console.ReadLine()?.Trim().ToUpper();

                if (saisie is "Q" or "EXIT")
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n  Au revoir ! — SD4 Structures de données\n");
                    Console.ResetColor();
                    break;
                }

                var module = Array.Find(_modules, m => m.Cle == saisie);

                if (module == default)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  Choix invalide. Réessayez.\n");
                    Console.ResetColor();
                    continue;
                }

                // ── Lancer le sous-menu choisi ────────────────────────────────
                Console.Clear();
                try
                {
                    // Le sous-menu (RunAll_Stack, RunAll_Queue, etc.) prend le
                    // contrôle jusqu'à ce que l'utilisateur en revienne.
                    // Quand LancerMenu() du sous-menu retourne, on revient ici.
                    module.Action();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n  Erreur inattendue : {ex.Message}");
                    Console.ResetColor();
                }

                // Retour au menu principal
                Console.Clear();
                AfficherBanniere();
            }
        }

        // ── Affichage ──────────────────────────────────────────────────────────

        private static void AfficherBanniere()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  ╔═══════════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║                                                           ║");
            Console.WriteLine("  ║      SD4 — Structures de données fondamentales            ║");
            Console.WriteLine("  ║      Cégep LaSalle · Hiver 2026                           ║");
            Console.WriteLine("  ║                                                           ║");
            Console.WriteLine("  ║      Projet : SD4_Structures                              ║");
            Console.WriteLine("  ║      Lib    : SD4_Lib  (ClassLibrary)                     ║");
            Console.WriteLine("  ║      Runner : SD4_Runner (Console App)                    ║");
            Console.WriteLine("  ║                                                           ║");
            Console.WriteLine("  ╚═══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        private static void AfficherMenu()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  ┌─── Choisir une structure de données ───────────────────────┐");
            Console.ResetColor();

            foreach (var (cle, titre, _) in _modules)
            {
                // Couleur par catégorie
                ConsoleColor couleur = cle switch
                {
                    "1" => ConsoleColor.Cyan,
                    "2" => ConsoleColor.Green,
                    "3" => ConsoleColor.Magenta,
                    "B" => ConsoleColor.Yellow,
                    "I" => ConsoleColor.DarkGray,
                    _ => ConsoleColor.Gray
                };

                Console.ForegroundColor = couleur;
                Console.WriteLine($"  │  [{cle}]  {titre}");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  │");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  │  [Q]  Quitter");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  └────────────────────────────────────────────────────────────┘");
            Console.ResetColor();
            Console.WriteLine();
            Console.Write("  Votre choix : ");
        }

        // ── Module B : Benchmark comparatif des 3 structures ──────────────────

        /// <summary>
        /// Lance un benchmark côte à côte des trois structures sur les mêmes
        /// opérations (insertion de 1000 éléments, retrait de 1000 éléments).
        ///
        /// Objectif pédagogique :
        ///   Voir sur un seul écran que FixedStack, FixedQueue et SinglyLinkedList
        ///   ont toutes O(1) pour les insertions/retraits aux extrémités,
        ///   mais avec des coûts mémoire différents (tableau fixe vs nœuds).
        /// </summary>
        private static void RunBenchmarkComparatif()
        {
            AfficherTitre("Benchmark comparatif — Pile / File / Liste (1000 éléments)");

            const int N = 1_000;

            // ── Pile ──────────────────────────────────────────────────────────
            BenchmarkHelper.PrintHeader($"FixedStack<int>  (capacité={N})");
            var fs = new FixedStack<int>(N);
            BenchmarkHelper.Measure($"{N}× Push       [O(1)]",
                () => { for (int i = 0; i < N; i++) fs.Push(i); });
            BenchmarkHelper.Measure($"{N}× Pop        [O(1)]",
                () => { while (!fs.IsEmpty) fs.Pop(); });
            BenchmarkHelper.PrintFooter();

            // ── File ──────────────────────────────────────────────────────────
            BenchmarkHelper.PrintHeader($"FixedQueue<int>  (capacité={N}, ring buffer)");
            var fq = new FixedQueue<int>(N);
            BenchmarkHelper.Measure($"{N}× Enqueue    [O(1)]",
                () => { for (int i = 0; i < N; i++) fq.Enqueue(i); });
            BenchmarkHelper.Measure($"{N}× Dequeue    [O(1)]",
                () => { while (!fq.IsEmpty) fq.Dequeue(); });
            BenchmarkHelper.PrintFooter();

            // ── Liste simplement chaînée ──────────────────────────────────────
            BenchmarkHelper.PrintHeader("SinglyLinkedList<int>");
            var sl = new SinglyLinkedList<int>();
            BenchmarkHelper.Measure($"{N}× AddFirst   [O(1)]",
                () => { for (int i = 0; i < N; i++) sl.AddFirst(i); });
            BenchmarkHelper.Measure($"{N}× RemoveFirst[O(1)]",
                () => { while (!sl.IsEmpty) sl.RemoveFirst(); });
            BenchmarkHelper.Measure($"{N}× AddLast    [O(1)]",
                () => { for (int i = 0; i < N; i++) sl.AddLast(i); });
            BenchmarkHelper.Measure($"{N}× RemoveLast [O(n) !]",
                () => { while (!sl.IsEmpty) sl.RemoveLast(); });
            BenchmarkHelper.PrintFooter();

            // ── Liste doublement chaînée ──────────────────────────────────────
            BenchmarkHelper.PrintHeader("DoublyLinkedList<int>  — RemoveLast O(1) grâce à Prev");
            var dl = new DoublyLinkedList<int>();
            BenchmarkHelper.Measure($"{N}× AddLast    [O(1)]",
                () => { for (int i = 0; i < N; i++) dl.AddLast(i); });
            BenchmarkHelper.Measure($"{N}× RemoveLast [O(1) — vs O(n) en Singly]",
                () => { while (!dl.IsEmpty) dl.RemoveLast(); });
            BenchmarkHelper.PrintFooter();

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\n  Observation clé :");
            Console.WriteLine("  SinglyLinkedList.RemoveLast est BEAUCOUP plus lent que DoublyLinkedList.RemoveLast.");
            Console.WriteLine("  Même complexité théorique O(n) vs O(1) — mais le benchmark le rend CONCRET.");
            Console.ResetColor();

            Console.WriteLine("\n  Appuyez sur une touche pour revenir...");
            Console.ReadKey(intercept: true);
        }

        // ── Module I : Info solution ───────────────────────────────────────────

        /// <summary>
        /// Affiche l'architecture de la solution et les objectifs pédagogiques.
        /// Utile en début de cours pour orienter les étudiants.
        /// </summary>
        private static void RunInfoSolution()
        {
            AfficherTitre("Architecture de la solution SD4_Structures");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  Solution : SD4_Structures.sln  (2 projets)");
            Console.ResetColor();
            Console.WriteLine();

            // SD4_Lib
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("  ┌─ SD4_Lib  (ClassLibrary — pas d'exe, que du code métier)");
            Console.ResetColor();

            void Dossier(string nom, string desc)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($"  │    📁 {nom,-28}");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(desc);
                Console.ResetColor();
            }

            Dossier("Interfaces/", "IStack, IQueue, ILinkedList, ICircularList...");
            Dossier("Utils/", "StackUtils, QueueUtils, ListUtils");
            Dossier("Benchmark/", "BenchmarkHelper  ← UNE SEULE copie, partagée");
            Dossier("Stack/", "FixedStack<T>, DynamicStack<T>");
            Dossier("Queue/", "FixedQueue<T>, DynamicQueue<T>");
            Dossier("LinkedList/", "Nodes, Singly, Doubly, Circular");
            Dossier("Exercices/", "Conventionnels + StructuresCode (TODO étudiants)");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  └────────────────────────────────────────────────────────");
            Console.ResetColor();
            Console.WriteLine();

            // SD4_Runner
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  ┌─ SD4_Runner  (Console App — le seul .exe)");
            Console.ResetColor();

            Dossier("RunAll/", "RunAll_Master ← vous êtes ici");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"  │    📄 {"RunAll_Stack.cs",-28}");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Menu pile  → LancerMenu() délégué depuis Master");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"  │    📄 {"RunAll_Queue.cs",-28}");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Menu file  → LancerMenu() délégué depuis Master");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"  │    📄 {"RunAll_LinkedList.cs",-28}");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Menu listes → LancerMenu() délégué depuis Master");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"  │    📄 {"Program.cs",-28}");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("RunAll_Master.LancerMenu()  ← 1 seule ligne");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  └────────────────────────────────────────────────────────");
            Console.ResetColor();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  Principe clé : SD4_Lib ne sait pas que SD4_Runner existe.");
            Console.WriteLine("  SD4_Runner connaît SD4_Lib (ProjectReference dans le .csproj).");
            Console.WriteLine("  → C'est la dépendance à sens unique qu'on retrouve en industrie.");
            Console.ResetColor();

            // Réflexion : lister les RunAll disponibles
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  Modules RunAll découverts par System.Reflection :");
            Console.ResetColor();

            var types = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => t.Name.StartsWith("RunAll_") && t.IsClass && t.IsAbstract && t.IsSealed)
                .OrderBy(t => t.Name);

            foreach (var t in types)
            {
                var methodes = t.GetMethods(BindingFlags.Public | BindingFlags.Static)
                                .Where(m => m.Name == "LancerMenu")
                                .Count();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"    • {t.Name,-30} LancerMenu() : {methodes}");
                Console.ResetColor();
            }

            Console.WriteLine("\n  Appuyez sur une touche pour revenir...");
            Console.ReadKey(intercept: true);
        }

        // ── Helper d'affichage ─────────────────────────────────────────────────

        private static void AfficherTitre(string titre)
        {
            Console.ForegroundColor = ConsoleColor.White;
            int w = 62;
            Console.WriteLine($"  ╔{new string('═', w)}╗");
            string tc = titre.PadLeft((w + titre.Length) / 2).PadRight(w);
            Console.WriteLine($"  ║{tc}║");
            Console.WriteLine($"  ╚{new string('═', w)}╝\n");
            Console.ResetColor();
        }
    }
}
