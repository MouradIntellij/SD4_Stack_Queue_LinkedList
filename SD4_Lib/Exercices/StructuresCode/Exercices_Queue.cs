namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  Exercices_Queue  —  Algorithmes AVEC file                     ║
    // ║                                                                  ║
    // ║  Les mêmes 4 exercices, résolus avec FixedQueue ou DynamicQueue.║
    // ║                                                                  ║
    // ║  Points clés à montrer aux étudiants :                          ║
    // ║  • Impression   : Dequeue devient O(1) grâce au ring buffer.   ║
    // ║  • BFS          : la file est l'outil NATUREL du BFS.          ║
    // ║  • Hot Potato   : rotation par Enqueue/Dequeue = élégant O(1). ║
    // ║  • Palindrome   : file + pile ensemble → O(n) espace mais      ║
    // ║                   démontre l'usage combiné des structures.      ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Implémentations utilisant une file pour les exercices FIFO.
    /// </summary>
    public class Exercices_Queue
    {
        public record ResultatAvecStats(
            object Resultat,
            int    NbOperations,
            string Complexite
        );

        // ── Exercice 1 : File d'impression (FIFO avec FixedQueue) ────────────

        /// <summary>
        /// Simule une file d'impression avec une FixedQueue circulaire.
        ///
        /// Avantage : Enqueue ET Dequeue sont O(1).
        /// Le ring buffer élimine le décalage coûteux de la version naïve.
        ///
        /// Complexité : O(n) total, O(1) par opération.
        /// </summary>
        public ResultatAvecStats SimulerImpression_Fixed(string[] documents)
        {
            int ops              = 0;
            var file             = new FixedQueue<string>(documents.Length);
            var ordreImpression  = new List<string>();

            // Enqueue de tous les documents : O(1) chacun
            foreach (string doc in documents)
            {
                file.Enqueue(doc);
                ops++;
            }

            // Dequeue et impression : O(1) chacun grâce au ring buffer
            while (file.TryDequeue(out string? imprime))
            {
                ordreImpression.Add(imprime!);
                ops++; // Dequeue O(1) — pas de décalage !
            }

            return new ResultatAvecStats(
                string.Join(" → ", ordreImpression),
                ops,
                "Enqueue O(1), Dequeue O(1) — ring buffer");
        }

        // ── Exercice 2 : Génération BFS par niveaux (DynamicQueue) ───────────

        /// <summary>
        /// Génère les nombres en ordre BFS avec une DynamicQueue.
        ///
        /// La file est la structure NATURELLE du BFS :
        ///   • Enfiler les enfants d'un nœud.
        ///   • Défiler pour traiter le prochain nœud.
        ///   • Résultat : ordre niveau par niveau (breadth-first).
        ///
        /// Pourquoi la file et PAS la pile ?
        ///   Avec une pile → DFS (Depth-First Search) : descend d'abord
        ///   dans les branches profondes, puis remonte.
        ///   Avec une file → BFS : traite tous les nœuds d'un niveau
        ///   avant de passer au niveau suivant.
        ///
        /// Complexité : O(n) — chaque nœud est enfilé/défilé une fois.
        /// </summary>
        public ResultatAvecStats GenererBFS_Dynamic(int niveaux)
        {
            int ops         = 0;
            var file        = new DynamicQueue<int>();
            var resultat    = new List<int>();
            int maxVal      = (1 << niveaux) - 1; // 2^niveaux - 1

            file.Enqueue(1); // Racine de l'arbre binaire
            ops++;

            while (file.TryDequeue(out int courant) && resultat.Count < maxVal)
            {
                resultat.Add(courant);
                ops++; // Dequeue O(1)

                // Enfiler les deux enfants dans l'arbre binaire implicite
                int gauche = courant * 2;
                int droite = courant * 2 + 1;

                if (gauche <= maxVal) { file.Enqueue(gauche); ops++; }
                if (droite <= maxVal) { file.Enqueue(droite); ops++; }
            }

            return new ResultatAvecStats(
                string.Join(", ", resultat),
                ops,
                "O(n) — chaque nœud enfilé/défilé une seule fois");
        }

        // ── Exercice 3 : Hot Potato (DynamicQueue) ────────────────────────────

        /// <summary>
        /// Jeu de Hot Potato avec une DynamicQueue.
        ///
        /// Astuce élégante avec la file :
        ///   Pour simuler k passes, au lieu de décaler dans un tableau,
        ///   on Dequeue k-1 fois et on Enqueue pour "passer" la patate.
        ///   Puis le k-ème est éliminé (Dequeue sans Enqueue).
        ///
        ///   Rotation sans décalage → O(1) par passe.
        ///
        /// Visualisation (joueurs=A,B,C,D,E, k=3) :
        ///   File initiale : [A][B][C][D][E]
        ///   Passe 1 : Dequeue(A) → Enqueue(A)   File : [B][C][D][E][A]
        ///   Passe 2 : Dequeue(B) → Enqueue(B)   File : [C][D][E][A][B]
        ///   Passe 3 : Dequeue(C) → ÉLIMINÉ       File : [D][E][A][B]
        ///
        /// Complexité : O(n × k) — mais chaque opération est O(1).
        /// </summary>
        public ResultatAvecStats HotPotato_Dynamic(string[] joueurs, int k)
        {
            int ops     = 0;
            var file    = new DynamicQueue<string>();

            foreach (string j in joueurs) { file.Enqueue(j); ops++; }

            while (file.Count > 1)
            {
                // Faire "passer" la patate k-1 fois
                for (int i = 0; i < k - 1; i++)
                {
                    file.Enqueue(file.Dequeue()); // Défile + refile = rotation O(1)
                    ops++;
                }

                // Le k-ème est éliminé
                string elimine = file.Dequeue();
                ops++;
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($"  [File] Éliminé : {elimine}");
                Console.ResetColor();
            }

            file.TryDequeue(out string? gagnant);
            return new ResultatAvecStats(gagnant!, ops, "O(n×k), opérations O(1) chacune");
        }

        // ── Exercice 4 : Palindrome (File + Pile ensemble) ───────────────────

        /// <summary>
        /// Vérifie si une chaîne est un palindrome en combinant file et pile.
        ///
        /// Technique :
        ///   • Enqueue chaque caractère dans une file (ordre original).
        ///   • Push chaque caractère dans une pile (ordre inversé).
        ///   • Comparer Dequeue vs Pop caractère par caractère.
        ///   Si différents → pas un palindrome.
        ///
        /// Démonstration pédagogique :
        ///   File (FIFO) : A B C B A   (ordre de lecture)
        ///   Pile (LIFO) : A B C B A   (ordre inversé = même pour palindrome!)
        ///
        /// Note : cette méthode utilise O(n) espace (2 structures).
        ///   La version conventionnelle (2 indices) est plus efficace en mémoire.
        ///   → L'objectif ici est de DÉMONTRER la combinaison des structures.
        ///
        /// Complexité : O(n) temps, O(n) espace.
        /// </summary>
        public ResultatAvecStats EstPalindrome_FileEtPile(string s)
        {
            int ops   = 0;
            var file  = new FixedQueue<char>(s.Length + 1);
            var pile  = new SD4_Lib.FixedStack<char>(s.Length + 1); // ← utilise StackLib !

            // Remplir file ET pile avec les caractères (ignore casse et espaces)
            foreach (char c in s.ToLower())
            {
                if (char.IsLetter(c))
                {
                    file.Enqueue(c);
                    pile.Push(c);
                    ops += 2;
                }
            }

            // Comparer tête de file vs sommet de pile
            while (!file.IsEmpty && !pile.IsEmpty)
            {
                char deFile  = file.Dequeue();
                char dePile  = pile.Pop();
                ops         += 2;

                if (deFile != dePile)
                    return new ResultatAvecStats(false, ops, "O(n) temps, O(n) espace");
            }

            return new ResultatAvecStats(true, ops, "O(n) temps, O(n) espace");
        }

        // ── Affichage ─────────────────────────────────────────────────────────

        public static void AfficherResultat(string nomAlgo, ResultatAvecStats r)
        {
            Console.WriteLine($"  {nomAlgo,-40} Résultat : {r.Resultat.ToString()!.PadRight(18)} " +
                              $"Ops : {r.NbOperations,6}   Complexité : {r.Complexite}");
        }
    }
}
