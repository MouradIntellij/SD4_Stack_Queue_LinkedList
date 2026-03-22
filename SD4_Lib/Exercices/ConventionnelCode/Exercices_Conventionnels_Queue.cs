namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  Exercices_Conventionnels  —  Algorithmes SANS file            ║
    // ║                                                                  ║
    // ║  Objectif pédagogique :                                         ║
    // ║  Montrer comment ces problèmes FIFO s'écrivent avec des         ║
    // ║  tableaux, des indices manuels ou des List<T> — puis comparer  ║
    // ║  avec la version file.                                          ║
    // ║                                                                  ║
    // ║  Exercices choisis :                                            ║
    // ║  1. Tampon circulaire manuel   (file d'impression)              ║
    // ║  2. Génération de nombres BFS  (ordre niveau par niveau)        ║
    // ║  3. Simulation caisse (client arrival / service time)          ║
    // ║  4. Hot Potato / Josephus      (élimination circulaire)         ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Implémentations conventionnelles (sans file) pour les exercices FIFO.
    /// </summary>
    public class Exercices_Conventionnels_Queue
    {
        // ── Résultat enrichi ──────────────────────────────────────────────────

        public record ResultatAvecStats(
            object Resultat,
            int NbOperations,
            string Complexite
        );

        // ── Exercice 1 : File d'impression (FIFO manuel) ─────────────────────

        /// <summary>
        /// Simule une file d'impression avec un tableau et deux indices manuels.
        ///
        /// Approche conventionnelle : tableau + front/rear gérés à la main.
        ///   Problème visible : si on Enqueue/Dequeue souvent, rear dépasse
        ///   la fin du tableau → gaspillage ou dépassement.
        ///   Solution "naïve" : décaler tout le tableau après chaque Dequeue → O(n).
        ///
        /// Complexité : Enqueue O(1), Dequeue O(n) car décalage.
        /// </summary>
        public ResultatAvecStats SimulerImpressionNaif(string[] documents)
        {
            int ops = 0;
            string[] tampon = new string[documents.Length];
            int taille = 0;
            var ordreImpression = new List<string>();

            // Enqueue de tous les documents
            foreach (string doc in documents)
            {
                tampon[taille++] = doc;
                ops++;
            }

            // Dequeue (imprime chaque document dans l'ordre FIFO)
            while (taille > 0)
            {
                // Retirer le premier élément
                string imprime = tampon[0];
                ordreImpression.Add(imprime);
                ops++;

                // Décaler tout le tableau vers la gauche → O(n) !
                for (int i = 0; i < taille - 1; i++)
                {
                    tampon[i] = tampon[i + 1];
                    ops++; // Chaque décalage = 1 opération
                }
                taille--;
            }

            return new ResultatAvecStats(
                string.Join(" → ", ordreImpression),
                ops,
                "Enqueue O(1), Dequeue O(n) — décalage");
        }

        // ── Exercice 2 : Génération BFS par niveaux (manuel) ─────────────────

        /// <summary>
        /// Génère les nombres de 1 à n en ordre BFS (niveaux d'un arbre binaire).
        ///
        /// Arbre binaire implicite :
        ///   Niveau 0 : 1
        ///   Niveau 1 : 2, 3
        ///   Niveau 2 : 4, 5, 6, 7
        ///   Niveau 3 : 8, 9, 10, 11, 12, 13, 14, 15
        ///
        /// Approche conventionnelle : List<int> comme file improvisée.
        /// List.RemoveAt(0) est O(n) car décale tous les éléments → inefficace.
        ///
        /// Complexité : O(n²) à cause du RemoveAt(0).
        /// </summary>
        public ResultatAvecStats GenererBFS_Naif(int niveaux)
        {
            int ops = 0;
            var liste = new List<int> { 1 }; // "File" avec List<int>
            var resultat = new List<int>();

            while (liste.Count > 0 && resultat.Count < (1 << niveaux) - 1)
            {
                int courant = liste[0];
                liste.RemoveAt(0); // O(n) : décale tous les éléments
                ops += liste.Count + 1; // +1 pour l'accès, +n pour le décalage

                resultat.Add(courant);

                int gauche = courant * 2;
                int droite = courant * 2 + 1;

                if (gauche <= (1 << niveaux) - 1) { liste.Add(gauche); ops++; }
                if (droite <= (1 << niveaux) - 1) { liste.Add(droite); ops++; }
            }

            return new ResultatAvecStats(
                string.Join(", ", resultat),
                ops,
                "O(n²) — RemoveAt(0) est O(n)");
        }

        // ── Exercice 3 : Hot Potato (Josephus simplifié) ─────────────────────

        /// <summary>
        /// Jeu de Hot Potato : les joueurs se passent une "patate chaude".
        /// Après k passes, le joueur qui la tient est éliminé.
        /// Retourne le dernier survivant.
        ///
        /// Approche conventionnelle : List<T> + index courant.
        /// Simulation de la rotation avec un indice modulo.
        /// RemoveAt est O(n) car décale les éléments.
        ///
        /// Complexité : O(n × k) — n joueurs × k passes avant chaque élimination.
        /// </summary>
        public ResultatAvecStats HotPotato_Naif(string[] joueurs, int k)
        {
            int ops = 0;
            var liste = new List<string>(joueurs);
            int index = 0;

            while (liste.Count > 1)
            {
                // Avancer de k positions dans la liste circulaire
                index = (index + k - 1) % liste.Count;
                ops += k; // k passes

                // Éliminer le joueur à cet index
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"  [Conv] Éliminé : {liste[index]}");
                Console.ResetColor();

                liste.RemoveAt(index); // O(n)
                ops += liste.Count;    // Coût du décalage

                // L'index reste au même endroit (les éléments se décalent)
                if (index == liste.Count) index = 0;
            }

            return new ResultatAvecStats(liste[0], ops, "O(n×k) — RemoveAt O(n)");
        }

        // ── Exercice 4 : Palindrome (manuel) ─────────────────────────────────

        /// <summary>
        /// Vérifie si une chaîne est un palindrome.
        ///
        /// Approche conventionnelle : deux indices (début et fin),
        /// on compare caractère par caractère en se rapprochant du centre.
        ///
        /// Cette approche est optimale (O(n/2) comparaisons) — c'est le
        /// contre-exemple : parfois le code conventionnel est MEILLEUR
        /// (moins de mémoire) que la version file ou pile.
        ///
        /// Complexité : O(n) temps, O(1) espace.
        /// </summary>
        public ResultatAvecStats EstPalindrome_Naif(string s)
        {
            int ops = 0;
            int gauche = 0;
            int droite = s.Length - 1;

            while (gauche < droite)
            {
                ops++;
                if (s[gauche] != s[droite])
                    return new ResultatAvecStats(false, ops, "O(n) temps, O(1) espace");
                gauche++;
                droite--;
            }

            return new ResultatAvecStats(true, ops, "O(n) temps, O(1) espace");
        }

        // ── Affichage ─────────────────────────────────────────────────────────

        public static void AfficherResultat(string nomAlgo, ResultatAvecStats r)
        {
            Console.WriteLine($"  {nomAlgo,-38} Résultat : {r.Resultat.ToString()!.PadRight(20)} " +
                              $"Ops : {r.NbOperations,6}   Complexité : {r.Complexite}");
        }
    }
}
