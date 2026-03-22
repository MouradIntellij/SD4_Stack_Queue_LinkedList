using System;

namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  Exercices_LinkedList  —  Algorithmes AVEC listes chaînées     ║
    // ║                                                                  ║
    // ║  6 exercices couvrant les 3 types de listes :                  ║
    // ║  1. Inversion       → SinglyLinkedList  (three-pointer algo)   ║
    // ║  2. Insertion/Suppr → SinglyLinkedList  (O(1) vs O(n) tableau) ║
    // ║  3. Parcours arrière → DoublyLinkedList (impossible en simple)  ║
    // ║  4. Detect. cycle   → SinglyLinkedList  (Floyd sur vrais nœuds)║
    // ║  5. Josephus        → CircularLinkedList (rotation naturelle)   ║
    // ║  6. Playlist circ.  → CircularLinkedList (Rotate O(1))         ║
    // ╚══════════════════════════════════════════════════════════════════╝

    public class Exercices_LinkedList
    {
        public record ResultatAvecStats(
            object Resultat,
            int    NbOperations,
            string Complexite
        );

        // ── Exercice 1 : Inversion de liste simplement chaînée ───────────────

        /// <summary>
        /// Inverse une SinglyLinkedList avec l'algorithme "three-pointer".
        ///
        /// Algorithme :
        ///   precedent = null
        ///   courant   = head
        ///   boucle (tant que courant != null) :
        ///     suivant          = courant.Next   // Sauvegarder avant d'écraser
        ///     courant.Next     = precedent       // Inverser le lien ←
        ///     precedent        = courant          // Avancer precedent
        ///     courant          = suivant          // Avancer courant
        ///
        ///   Avant : [A]→[B]→[C]→[D]→null
        ///   Étape 1 : null←[A]  [B]→[C]→[D]→null
        ///   Étape 2 : null←[A]←[B]  [C]→[D]→null
        ///   Étape 3 : null←[A]←[B]←[C]  [D]→null
        ///   Étape 4 : null←[A]←[B]←[C]←[D]
        ///   head = [D]  → [D]→[C]→[B]→[A]→null ✓
        ///
        /// Complexité : O(n) temps, O(1) espace supplémentaire.
        /// </summary>
        public ResultatAvecStats InverserListe(int[] valeurs)
        {
            int ops   = 0;
            var liste = ListUtils.FromArray(valeurs);

            // Capture avant inversion
            string avant = string.Join(" → ", liste);

            // Inversion : on utilise la méthode utilitaire (qui encapsule l'algo)
            ListUtils.Inverser(liste);
            ops = valeurs.Length; // O(n) — un passage complet

            string apres = string.Join(" → ", liste);
            return new ResultatAvecStats(
                $"Avant: {avant}  |  Après: {apres}",
                ops, "O(n) temps, O(1) espace (three-pointer)");
        }

        // ── Exercice 2 : Insertion et suppression au milieu ──────────────────

        /// <summary>
        /// Démontre que l'insertion/suppression au milieu d'une liste chaînée
        /// est O(1) UNE FOIS qu'on a la référence du nœud.
        ///
        /// (La recherche pour trouver le bon endroit reste O(n),
        ///  mais l'insertion elle-même ne décale rien.)
        ///
        /// Comparaison clé :
        ///   Tableau   : INSERT au milieu → décaler n/2 éléments en moyenne → O(n).
        ///   Liste     : INSERT au milieu → rebrancher 2 liens → O(1).
        ///   (Le O(n) de la liste vient de la RECHERCHE, pas de l'insertion.)
        /// </summary>
        public ResultatAvecStats InsererEtSupprimer(int[] valeurs, int apresValeur, int nouvelleValeur)
        {
            int ops   = 0;
            var liste = ListUtils.FromArray(valeurs);
            string avant = string.Join(" → ", liste);

            // Recherche : O(n)
            // Insertion : O(1) — juste 2 rebrancher
            liste.AddAfter(apresValeur, nouvelleValeur);
            ops = valeurs.Length / 2; // Environ n/2 pour trouver le milieu

            string apresInsert = string.Join(" → ", liste);

            // Suppression : O(n) recherche + O(1) suppression
            liste.Remove(nouvelleValeur);
            ops += valeurs.Length / 2;

            string apresSuppr = string.Join(" → ", liste);

            return new ResultatAvecStats(
                $"Original: {avant}\nAprès insert: {apresInsert}\nAprès suppr: {apresSuppr}",
                ops, "Recherche O(n) + Insertion/Suppression O(1)");
        }

        // ── Exercice 3 : Parcours arrière (DoublyLinkedList) ─────────────────

        /// <summary>
        /// Parcours d'une liste doublement chaînée de la queue vers la tête.
        ///
        /// Impossible avec une liste simplement chaînée sans la reconstruire.
        /// Possible en O(n) grâce aux liens Prev de DoublyLinkedList.
        ///
        /// Cas d'usage concret : historique de navigation (bouton "retour"),
        /// éditeur de texte avec undo/redo, défilement arrière d'une playlist.
        /// </summary>
        public ResultatAvecStats ParcoursArriere(string[] valeurs)
        {
            int ops   = 0;
            var liste = ListUtils.DoublyFromArray(valeurs);

            string avantStr   = string.Join(" ⇄ ", liste);

            var arriere = new List<string>();
            foreach (string s in liste.Reversed())
            {
                arriere.Add(s);
                ops++;
            }

            return new ResultatAvecStats(
                $"Avant: {avantStr}\nArrière: {string.Join(" ⇄ ", arriere)}",
                ops, "O(n) grâce aux liens Prev — impossible en liste simple");
        }

        // ── Exercice 4 : Détection de cycle (Floyd sur vrais nœuds) ──────────

        /// <summary>
        /// Détecte un cycle dans une SinglyLinkedList en créant artificiellement
        /// une boucle, puis applique l'algorithme de Floyd sur de vrais nœuds.
        ///
        /// Floyd (lièvre et tortue) sur une liste chaînée :
        ///   tortue avance de 1 lien à la fois.
        ///   lièvre avance de 2 liens à la fois.
        ///   Si cycle : ils se retrouvent forcément sur le même nœud.
        ///   Preuve : dans un cycle de longueur c, après au plus c étapes,
        ///            la distance entre eux diminue de 1 à chaque pas.
        ///
        /// Cette version utilise les RÉFÉRENCES d'objets (pas des indices),
        /// ce qui est plus réaliste qu'une version tableau.
        ///
        /// Complexité : O(n) temps, O(1) espace.
        /// </summary>
        public ResultatAvecStats DetecterCycle_Floyd_Reel(int n, bool creerCycle)
        {
            int ops = 0;

            // Construire une liste de n nœuds
            var noeuds = new SinglyNode<int>[n];
            for (int i = 0; i < n; i++)
                noeuds[i] = new SinglyNode<int>(i + 1);

            // Chaîner les nœuds
            for (int i = 0; i < n - 1; i++)
                noeuds[i].Next = noeuds[i + 1];

            // Créer un cycle si demandé : le dernier pointe vers le milieu
            if (creerCycle)
                noeuds[n - 1].Next = noeuds[n / 2];

            // Algorithme de Floyd
            var tortue = noeuds[0];
            var lievre = noeuds[0];
            bool cycle = false;

            while (lievre != null && lievre.Next != null)
            {
                tortue = tortue.Next!;       // Tortue : 1 saut
                lievre = lievre.Next.Next!;  // Lièvre : 2 sauts
                ops++;

                if (tortue == lievre)        // Comparaison de RÉFÉRENCES (pas de valeurs)
                {
                    cycle = true;
                    break;
                }
            }

            return new ResultatAvecStats(
                cycle ? $"Cycle détecté après {ops} itérations" : "Pas de cycle",
                ops, "O(n) temps, O(1) espace (Floyd sur vrais nœuds)");
        }

        // ── Exercice 5 : Josephus avec CircularLinkedList ────────────────────

        /// <summary>
        /// Problème de Josephus avec une liste circulaire.
        ///
        /// Élégance de la liste circulaire :
        ///   • Rotate() avance d'un nœud → O(1).
        ///   • RemoveFirst() élimine le nœud courant → O(1).
        ///   • Pas de modulo à calculer, pas de RemoveAt(index).
        ///   • La structure REPRÉSENTE directement le problème.
        ///
        /// Complexité : O(n × k) comme la version naïve,
        ///              MAIS chaque opération est O(1) au lieu de O(n).
        /// </summary>
        public ResultatAvecStats Josephus_Circulaire(string[] personnes, int k)
        {
            int ops      = 0;
            var liste    = ListUtils.CircularFromArray(personnes);
            var elimines = new List<string>();

            while (liste.Count > 1)
            {
                // Avancer de k-1 rotations (O(1) chacune)
                for (int i = 0; i < k - 1; i++)
                {
                    liste.Rotate();
                    ops++;
                }

                // Éliminer le nœud courant
                string elimine = liste.RemoveFirst();
                elimines.Add(elimine);
                ops++;

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($"  [Circulaire] Éliminé : {elimine}");
                Console.ResetColor();
            }

            return new ResultatAvecStats(
                $"Survivant: {liste.PeekFirst()} | Éliminés: {string.Join("→", elimines)}",
                ops, "O(n×k), mais O(1) par opération grâce à Rotate");
        }

        // ── Exercice 6 : Playlist circulaire (CircularLinkedList) ────────────

        /// <summary>
        /// Playlist circulaire avec insertions/suppressions dynamiques.
        ///
        /// Avantage sur le tableau :
        ///   • Ajouter une chanson n'importe où : O(1) insertion (après O(n) recherche).
        ///   • Supprimer une chanson : O(1) suppression (après O(n) recherche).
        ///   • Pas de décalage, pas de recréation de tableau.
        ///
        /// Démonstration :
        ///   1. Playlist initiale avec 4 chansons.
        ///   2. Lire les 6 premières.
        ///   3. Insérer "Bonus Track" après "Song2".
        ///   4. Lire 4 de plus (on voit le Bonus Track apparaître).
        ///   5. Supprimer "Song1" (la playlist continue sans elle).
        /// </summary>
        public ResultatAvecStats PlaylistCirculaire(string[] chansons, int nbLectures)
        {
            int ops      = 0;
            var playlist = ListUtils.CircularFromArray(chansons);
            var lectures = new List<string>();

            // Phase 1 : lectures normales
            for (int i = 0; i < nbLectures; i++)
            {
                lectures.Add(playlist.Current);
                playlist.Rotate();
                ops++;
            }

            string phase1 = string.Join(" → ", lectures);

            // Phase 2 : insérer une chanson bonus
            playlist.AddAfter(chansons[1], "🎵 Bonus");
            lectures.Clear();

            for (int i = 0; i < nbLectures / 2; i++)
            {
                lectures.Add(playlist.Current);
                playlist.Rotate();
                ops++;
            }

            return new ResultatAvecStats(
                $"Avant insertion: {phase1}\nAprès insertion: {string.Join(" → ", lectures)}",
                ops, "Rotate O(1), AddAfter O(n) recherche + O(1) insertion");
        }

        // ── Affichage ─────────────────────────────────────────────────────────

        public static void AfficherResultat(string nomAlgo, ResultatAvecStats r)
        {
            string res = r.Resultat.ToString()!;
            Console.WriteLine($"  {nomAlgo,-42} Ops:{r.NbOperations,6}  [{r.Complexite}]");
            foreach (string ligne in res.Split('\n'))
                Console.WriteLine($"    → {ligne}");
        }
    }
}
