namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  Exercices_Conventionnels  —  Algorithmes SANS liste chaînée   ║
    // ║                                                                  ║
    // ║  Exercices choisis pour illustrer les FAIBLESSES du tableau :   ║
    // ║  1. Inversion d'un tableau   (O(n) échanges — très bien)        ║
    // ║  2. Insertion au milieu      (O(n) décalages — douloureux)      ║
    // ║  3. Suppression au milieu    (O(n) décalages)                   ║
    // ║  4. Détection de cycle       (Floyd — 2 indices, O(1) espace)   ║
    // ║  5. Hot Potato / Josephus    (List.RemoveAt O(n))               ║
    // ║  6. Playlist circulaire      (tableau avec modulo)              ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Implémentations conventionnelles (tableau / List) des exercices classiques.
    /// </summary>
    public class Exercices_Conventionnels_LinkedList
    {
        public record ResultatAvecStats(
            object Resultat,
            int NbOperations,
            string Complexite
        );

        // ── Exercice 1 : Inversion d'un tableau ──────────────────────────────

        /// <summary>
        /// Inverse un tableau EN PLACE avec deux indices (gauche/droite).
        ///
        /// Algorithme optimal pour un tableau :
        ///   gauche=0, droite=n-1
        ///   Tant que gauche &lt; droite : échanger, avancer les deux.
        ///   n/2 échanges au total.
        ///
        /// Complexité : O(n) temps, O(1) espace. ← Très bien pour un tableau.
        /// Comparaison : la liste chaînée fait aussi O(n) mais est plus complexe
        ///               à implémenter (rebrancher les liens).
        /// </summary>
        public ResultatAvecStats InverserTableau(int[] tab)
        {
            int ops = 0;
            int gauche = 0;
            int droite = tab.Length - 1;
            var copie = (int[])tab.Clone();

            while (gauche < droite)
            {
                // Échange classique avec variable temporaire
                int tmp = copie[gauche];
                copie[gauche] = copie[droite];
                copie[droite] = tmp;
                gauche++;
                droite--;
                ops++;
            }

            return new ResultatAvecStats(
                string.Join(", ", copie), ops, "O(n) temps, O(1) espace");
        }

        // ── Exercice 2 : Insertion au milieu d'un tableau ────────────────────

        /// <summary>
        /// Insère une valeur à un index donné dans un tableau.
        ///
        /// Problème : les tableaux ont une taille fixe.
        ///   → Doit créer un nouveau tableau de taille+1.
        ///   → Doit copier les éléments avec décalage.
        ///
        /// Complexité : O(n) — décalage de tous les éléments après l'index.
        /// Comparaison : la liste chaînée fait O(1) pour l'insertion
        ///               (si on a déjà la référence du nœud précédent).
        /// </summary>
        public ResultatAvecStats InsererAuMilieu(int[] tab, int index, int valeur)
        {
            int ops = 0;
            int[] copie = new int[tab.Length + 1]; // Nouveau tableau

            // Copier les éléments AVANT l'index
            for (int i = 0; i < index; i++)
            {
                copie[i] = tab[i];
                ops++;
            }

            // Insérer la valeur
            copie[index] = valeur;
            ops++;

            // Copier les éléments APRÈS l'index (décalés de 1)
            for (int i = index; i < tab.Length; i++)
            {
                copie[i + 1] = tab[i];
                ops++; // Chaque décalage = 1 opération
            }

            return new ResultatAvecStats(
                string.Join(", ", copie), ops,
                $"O(n) — {tab.Length - index} décalage(s) nécessaires");
        }

        // ── Exercice 3 : Suppression au milieu d'un tableau ──────────────────

        /// <summary>
        /// Supprime l'élément à un index donné.
        ///
        /// Même problème que l'insertion : il faut décaler tous les éléments
        /// qui suivent vers la gauche.
        ///
        /// Complexité : O(n).
        /// Comparaison : la liste chaînée fait O(1) (rebrancher 2 liens).
        /// </summary>
        public ResultatAvecStats SupprimerAuMilieu(int[] tab, int index)
        {
            int ops = 0;
            int[] copie = new int[tab.Length - 1];

            for (int i = 0, j = 0; i < tab.Length; i++)
            {
                if (i == index) { ops++; continue; } // Sauter l'élément supprimé
                copie[j++] = tab[i];
                ops++;
            }

            return new ResultatAvecStats(
                string.Join(", ", copie), ops,
                $"O(n) — {tab.Length - index - 1} décalage(s)");
        }

        // ── Exercice 4 : Détection de cycle (algorithme de Floyd) ────────────

        /// <summary>
        /// Détecte si un tableau "simulant" une liste contient un cycle.
        /// Utilise l'algorithme de Floyd (lièvre et tortue) avec indices.
        ///
        /// Dans un vrai scénario, un tableau ne peut pas avoir de cycles
        /// (les indices sont bornés). On simule une "liste" avec un tableau
        /// d'indices "next" : next[i] = indice du suivant de i.
        ///
        /// Ex: next = [1, 2, 3, 1] → 0→1→2→3→1→2→... (cycle en 1)
        ///
        /// Algorithme Floyd O(n) temps, O(1) espace :
        ///   lièvre avance de 2, tortue de 1.
        ///   Si cycle : ils se rejoignent forcément.
        ///   Si pas de cycle : lièvre atteint la fin (index invalide).
        /// </summary>
        public ResultatAvecStats DetecterCycle_Floyd(int[] next, int debut)
        {
            int ops = 0;
            int tortue = debut;
            int lievre = debut;
            bool cycle = false;

            while (lievre >= 0 && lievre < next.Length)
            {
                tortue = next[tortue];             // Avance de 1
                int intermediaire = next[lievre];  // Lièvre : 1er saut
                ops++;

                if (intermediaire < 0 || intermediaire >= next.Length) break;
                lievre = next[intermediaire];       // Lièvre : 2ème saut
                ops++;

                if (tortue == lievre) { cycle = true; break; }
            }

            return new ResultatAvecStats(
                cycle ? "Cycle détecté" : "Pas de cycle",
                ops, "O(n) temps, O(1) espace (Floyd)");
        }

        // ── Exercice 5 : Josephus (Hot Potato) avec List<T> ─────────────────

        /// <summary>
        /// Problème de Josephus : n personnes en cercle, éliminer chaque k-ème.
        /// Retourne l'ordre d'élimination et le survivant.
        ///
        /// Approche : List<T> avec index modulo.
        /// List.RemoveAt = O(n) à chaque élimination.
        /// n éliminations → O(n²) total.
        /// </summary>
        public ResultatAvecStats Josephus_Naif(string[] personnes, int k)
        {
            int ops = 0;
            var liste = new List<string>(personnes);
            int index = 0;
            var elimines = new List<string>();

            while (liste.Count > 1)
            {
                index = (index + k - 1) % liste.Count;
                elimines.Add(liste[index]);
                liste.RemoveAt(index); // O(n) : décale tout !
                ops += liste.Count + 1;
                if (index == liste.Count) index = 0;
            }

            string survivant = liste[0];
            return new ResultatAvecStats(
                $"Survivant: {survivant} | Éliminés: {string.Join("→", elimines)}",
                ops, "O(n²) — RemoveAt O(n) × n éliminations");
        }

        // ── Exercice 6 : Playlist circulaire (tableau + modulo) ──────────────

        /// <summary>
        /// Simule une playlist circulaire avec un tableau et un index modulo.
        ///
        /// Approche : index = (index + 1) % longueur
        ///   → Revient au début automatiquement.
        ///   → Très efficace pour un nombre fixe de chansons.
        ///
        /// Limite : impossible d'insérer ou supprimer des chansons sans
        ///          recréer le tableau (O(n)).
        /// Complexité : O(1) par chanson suivante, O(n) pour modifier.
        /// </summary>
        public ResultatAvecStats PlaylistCirculaire(string[] chansons, int nbLectures)
        {
            int ops = 0;
            int index = 0;
            var lectures = new List<string>();

            for (int i = 0; i < nbLectures; i++)
            {
                lectures.Add(chansons[index]);
                index = (index + 1) % chansons.Length; // Modulo = retour au début
                ops++;
            }

            return new ResultatAvecStats(
                string.Join(" → ", lectures), ops,
                "O(1) par lecture, O(n) pour insérer/supprimer");
        }

        // ── Affichage ─────────────────────────────────────────────────────────

        public static void AfficherResultat(string nomAlgo, ResultatAvecStats r)
        {
            string res = r.Resultat.ToString()!;
            if (res.Length > 50) res = res[..47] + "...";
            Console.WriteLine($"  {nomAlgo,-40} Ops:{r.NbOperations,6}  [{r.Complexite}]");
            Console.WriteLine($"    → {res}");
        }
    }
}
