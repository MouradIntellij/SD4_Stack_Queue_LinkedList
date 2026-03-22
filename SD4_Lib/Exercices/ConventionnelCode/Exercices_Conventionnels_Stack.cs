namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  Exercices_Conventionnels  —  Algorithmes SANS pile             ║
    // ║                                                                 ║
    // ║  Objectif pédagogique :                                         ║
    // ║  Montrer comment ces algorithmes s'écrivent naturellement       ║
    // ║  avec des compteurs, des boucles et des tableaux — PUIS         ║
    // ║  comparer avec la version utilisant une pile.                   ║
    // ║                                                                 ║
    // ║  Chaque méthode inclut un compteur d'opérations pour           ║
    // ║  visualiser la complexité empiriquement.                        ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Implémentations conventionnelles (sans pile) des exercices classiques.
    /// Chaque méthode retourne un <see cref="ResultatAvecStats"/> qui inclut
    /// le résultat ET les statistiques d'exécution.
    /// </summary>
    public class Exercices_Conventionnels_Stack
    {
        // ── Résultat enrichi ──────────────────────────────────────────────────

        /// <summary>
        /// Encapsule un résultat de calcul + des métriques d'exécution.
        /// Permet de comparer le nombre d'opérations entre les approches.
        /// </summary>
        public record ResultatAvecStats(
            object Resultat,         // Le résultat de l'algorithme
            int    NbOperations,     // Nombre d'opérations de base (comptées manuellement)
            string Complexite        // Complexité théorique en notation Big-O
        );

        // ── Exercice 1 : Équilibre des parenthèses ────────────────────────────

        /// <summary>
        /// Vérifie que les parenthèses ( ), [ ] et { } sont bien équilibrées.
        ///
        /// Approche conventionnelle : un COMPTEUR par type d'ouverture.
        ///   • On incrémente quand on voit '(' / '[' / '{'.
        ///   • On décrémente quand on voit ')' / ']' / '}'.
        ///   • Si un compteur devient négatif : fermeture sans ouverture → déséquilibre.
        ///   • À la fin : si tous les compteurs = 0, c'est équilibré.
        ///
        /// Limite de cette approche : elle ne détecte pas "{)" comme invalide,
        /// car elle ne vérifie pas l'ORDRE des fermetures, seulement les comptes.
        /// (La version pile, elle, le détecte → avantage de la pile.)
        ///
        /// Complexité : O(n) temps, O(1) espace (juste 3 compteurs).
        /// </summary>
        public ResultatAvecStats EstEquilibre(string s)
        {
            int ops = 0;                  // Compteur d'opérations
            int parentheseO = 0;          // Nombre de '(' non fermées
            int crochetO    = 0;          // Nombre de '[' non fermés
            int accoladeO   = 0;          // Nombre de '{' non fermées

            foreach (char c in s)
            {
                ops++; // Chaque caractère lu = 1 opération

                if      (c == '(') parentheseO++;
                else if (c == ')')
                {
                    if (parentheseO == 0)
                        return new ResultatAvecStats(false, ops, "O(n)");
                    parentheseO--;
                }
                else if (c == '[') crochetO++;
                else if (c == ']')
                {
                    if (crochetO == 0)
                        return new ResultatAvecStats(false, ops, "O(n)");
                    crochetO--;
                }
                else if (c == '{') accoladeO++;
                else if (c == '}')
                {
                    if (accoladeO == 0)
                        return new ResultatAvecStats(false, ops, "O(n)");
                    accoladeO--;
                }
            }

            bool equilibre = parentheseO == 0 && crochetO == 0 && accoladeO == 0;
            return new ResultatAvecStats(equilibre, ops, "O(n)");
        }

        // ── Exercice 2 : Inversion de chaîne ──────────────────────────────────

        /// <summary>
        /// Inverse une chaîne de caractères.
        ///
        /// Approche conventionnelle : parcourir la chaîne de la FIN vers le DÉBUT
        /// et concaténer chaque caractère dans une nouvelle chaîne.
        ///
        /// Attention : la concaténation de chaînes (+=) est O(n) à chaque étape
        /// car elle crée un nouvel objet string. Pour n caractères → O(n²) au total.
        ///
        /// Version optimisée : utiliser StringBuilder (non montrée ici, pour comparaison).
        /// Version avec pile : chaque caractère est poussé puis dépilé → O(n) temps,
        /// mais utilise O(n) espace supplémentaire (la pile).
        ///
        /// Complexité ici : O(n²) temps (concaténation naïve), O(n) espace.
        /// </summary>
        public ResultatAvecStats Inverser(string s)
        {
            int ops      = 0;
            string res   = ""; // Mauvaise pratique : crée un nouvel objet à chaque +=

            for (int i = s.Length - 1; i >= 0; i--)
            {
                res += s[i]; // += = création d'un nouvel objet string : coûteux !
                ops++;
            }

            return new ResultatAvecStats(res, ops, "O(n²) (concaténation naïve)");
        }

        /// <summary>
        /// Version optimisée de l'inversion avec StringBuilder.
        /// StringBuilder évite les copies répétées : O(n) temps.
        /// Montrée ici pour comparer avec la version naïve ci-dessus.
        /// </summary>
        public ResultatAvecStats InverserOptimise(string s)
        {
            int ops             = 0;
            var sb              = new System.Text.StringBuilder(s.Length);

            for (int i = s.Length - 1; i >= 0; i--)
            {
                sb.Append(s[i]); // Append : O(1) amorti
                ops++;
            }

            return new ResultatAvecStats(sb.ToString(), ops, "O(n) (StringBuilder)");
        }

        // ── Exercice 3 : Conversion décimal → binaire ─────────────────────────

        /// <summary>
        /// Convertit un entier décimal en chaîne binaire.
        ///
        /// Algorithme : divisions successives par 2.
        ///   • À chaque étape : prendre le reste (n % 2) → c'est un bit du binaire.
        ///   • Les bits s'accumulent EN ORDRE INVERSE (le premier calculé est le LSB).
        ///
        /// Approche conventionnelle : on PRÉFIXE la chaîne (binaire = bit + binaire).
        /// Cela signifie recréer la chaîne à chaque itération → O(n) par étape.
        ///
        /// Version avec pile : on POUSSE les bits, puis on les DÉPILE → ordre naturel.
        /// La pile gère l'inversion automatiquement !
        ///
        /// Complexité : O(log₂ n) divisions, mais chaque préfixage est O(longueur actuelle).
        /// </summary>
        public ResultatAvecStats DecimalEnBinaire(int n)
        {
            int ops = 0;

            if (n == 0) return new ResultatAvecStats("0", 1, "O(log n)");

            string binaire = "";

            while (n > 0)
            {
                int bit    = n % 2;                 // Reste = prochain bit (LSB d'abord)
                binaire    = bit + binaire;          // Préfixe : reconstruit la chaîne à chaque fois
                n         /= 2;                      // Division entière par 2
                ops++;
            }

            return new ResultatAvecStats(binaire, ops, "O(log n) divisions, O(log²n) string ops");
        }

        // ── Affichage ─────────────────────────────────────────────────────────

        /// <summary>Affiche le résultat d'un algorithme avec ses statistiques.</summary>
        public static void AfficherResultat(string nomAlgo, ResultatAvecStats r)
        {
            Console.WriteLine($"  {nomAlgo,-35} Résultat : {r.Resultat,-15} " +
                              $"Opérations : {r.NbOperations,5}   Complexité : {r.Complexite}");
        }
    }
}
