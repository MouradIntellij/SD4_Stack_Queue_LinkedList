namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  Exercices_Stack  —  Algorithmes AVEC pile                     ║
    // ║                                                                 ║
    // ║  Objectif pédagogique :                                         ║
    // ║  Montrer comment UNE PILE simplifie et corrige des algorithmes  ║
    // ║  que le code conventionnel traite maladroitement.               ║
    // ║                                                                 ║
    // ║  Chaque exercice est résolu d'abord avec FixedStack, puis avec  ║
    // ║  DynamicStack, et les compteurs permettent de comparer.        ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Implémentations utilisant une pile pour les exercices classiques.
    /// </summary>
    public class Exercices_Stack
    {
        // ── Résultat enrichi ──────────────────────────────────────────────────

        /// <summary>
        /// Résultat d'un algorithme avec métriques d'exécution.
        /// </summary>
        public record ResultatAvecStats(
            object Resultat,
            int    NbOperations,
            string Complexite
        );

        // ── Exercice 1 : Équilibre des parenthèses (version pile) ─────────────

        /// <summary>
        /// Vérifie l'équilibre des parenthèses avec une pile.
        ///
        /// Avantage sur la version compteurs :
        ///   La pile détecte les ERREURS D'ORDRE, ex. "{)" → invalide.
        ///   Les compteurs auraient répondu "équilibré" par erreur !
        ///
        /// Algorithme :
        ///   • Ouvrant → Push sur la pile.
        ///   • Fermant → Peek : le sommet doit être l'ouvrant correspondant.
        ///               Pop si correct, retourne false sinon.
        ///   • À la fin : la pile doit être VIDE (tout est fermé).
        ///
        /// Complexité : O(n) temps, O(n) espace (pile contient au pire n/2 éléments).
        /// </summary>
        public ResultatAvecStats EstEquilibre_Fixed(string s)
        {
            int ops             = 0;
            // FixedStack de taille s.Length (cas extrême : tout des ouvrants)
            var pile            = new FixedStack<char>(Math.Max(1, s.Length));

            foreach (char c in s)
            {
                ops++;

                // Ouvrant : on l'empile
                if (c == '(' || c == '[' || c == '{')
                {
                    pile.Push(c);
                }
                // Fermant : vérifier que le sommet est l'ouvrant correspondant
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (pile.IsEmpty) return new ResultatAvecStats(false, ops, "O(n)");

                    char sommet = pile.Pop(); ops++; // Pop = 1 opération de plus

                    // L'ouvrant au sommet doit correspondre au fermant courant
                    bool correspondance =
                        (c == ')' && sommet == '(') ||
                        (c == ']' && sommet == '[') ||
                        (c == '}' && sommet == '{');

                    if (!correspondance) return new ResultatAvecStats(false, ops, "O(n)");
                }
            }

            // La pile doit être vide : tous les ouvrants ont été fermés
            bool equilibre = pile.IsEmpty;
            return new ResultatAvecStats(equilibre, ops, "O(n)");
        }

        // ── Exercice 2 : Inversion de chaîne (version pile) ──────────────────

        /// <summary>
        /// Inverse une chaîne en utilisant une pile dynamique.
        ///
        /// Principe LIFO = inversion naturelle :
        ///   • Phase 1 (Push) : on empile chaque caractère dans l'ordre.
        ///   • Phase 2 (Pop)  : on dépile → l'ordre est INVERSÉ automatiquement.
        ///
        ///   Exemple : "BONJOUR"
        ///   Push → pile : [R][U][O][J][N][O][B]  ← sommet = R (dernier empilé)
        ///   Pop  →       R U O J N O B
        ///   Résultat     : "RUOJNOB" = "BONJOUR" inversé ✓
        ///
        /// Avantage : O(n) temps ET espace.
        /// Complexité : O(n) temps, O(n) espace (la pile stocke tous les caractères).
        /// </summary>
        public ResultatAvecStats Inverser_Dynamic(string s)
        {
            int ops             = 0;
            var pile            = new DynamicStack<char>();
            var sb              = new System.Text.StringBuilder(s.Length);

            // Phase 1 : empiler tous les caractères (ordre original)
            foreach (char c in s)
            {
                pile.Push(c);
                ops++;
            }

            // Phase 2 : dépiler (ordre inversé grâce au LIFO)
            while (pile.TryPop(out char c2))
            {
                sb.Append(c2);
                ops++;
            }

            return new ResultatAvecStats(sb.ToString(), ops, "O(n)");
        }

        // ── Exercice 3 : Conversion décimal → binaire (version pile) ─────────

        /// <summary>
        /// Convertit un entier décimal en binaire via une pile.
        ///
        /// Avantage sur la version compteurs :
        ///   L'algorithme calcule les bits du MOINS significatif au PLUS significatif.
        ///   La pile inverse automatiquement → on lit le bon ordre en dépilant.
        ///   Plus besoin de préfixer la chaîne à chaque fois !
        ///
        /// Algorithme :
        ///   n = 13 :
        ///     13 % 2 = 1 → Push(1)     pile: [1]
        ///      6 % 2 = 0 → Push(0)     pile: [0][1]
        ///      3 % 2 = 1 → Push(1)     pile: [1][0][1]
        ///      1 % 2 = 1 → Push(1)     pile: [1][1][0][1]
        ///   Dépiler : 1 1 0 1 → "1101" ✓
        ///
        /// Complexité : O(log₂ n) temps, O(log₂ n) espace.
        /// </summary>
        public ResultatAvecStats DecimalEnBinaire_Fixed(int n)
        {
            int ops = 0;

            if (n == 0) return new ResultatAvecStats("0", 1, "O(log n)");

            // La pile a besoin de log₂(n) + 1 cases au maximum
            int capaciteMax     = (int)Math.Ceiling(Math.Log2(n + 1)) + 1;
            var pile            = new FixedStack<int>(capaciteMax);
            var sb              = new System.Text.StringBuilder();

            // Phase 1 : pousser les bits (LSB en premier)
            while (n > 0)
            {
                pile.Push(n % 2);
                n /= 2;
                ops++;
            }

            // Phase 2 : dépiler (MSB en premier grâce au LIFO)
            while (pile.TryPop(out int bit))
            {
                sb.Append(bit);
                ops++;
            }

            return new ResultatAvecStats(sb.ToString(), ops, "O(log n)");
        }

        // ── Affichage ─────────────────────────────────────────────────────────

        /// <summary>Affiche le résultat avec ses statistiques.</summary>
        public static void AfficherResultat(string nomAlgo, ResultatAvecStats r)
        {
            Console.WriteLine($"  {nomAlgo,-35} Résultat : {r.Resultat,-15} " +
                              $"Opérations : {r.NbOperations,5}   Complexité : {r.Complexite}");
        }
    }
}
