namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  IStack<T>  —  Interface générique commune à toutes les piles   ║
    // ║                                                                  ║
    // ║  Pourquoi une interface ?                                        ║
    // ║  • Contrat : garantit que TOUTES les piles ont les mêmes        ║
    // ║    opérations de base, quelle que soit leur implémentation.     ║
    // ║  • Abstraction : le code appelant ne connaît pas les détails    ║
    // ║    internes (tableau fixe, tableau dynamique, liste chaînée...) ║
    // ║  • Substitution (Liskov) : on peut changer d'implémentation     ║
    // ║    sans modifier le code qui utilise la pile.                   ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Interface générique commune pour toutes les implémentations de pile (LIFO).
    /// LIFO = Last In, First Out : le dernier élément ajouté est le premier retiré.
    /// </summary>
    /// <typeparam name="T">Type des éléments stockés dans la pile.</typeparam>
    public interface IStack<T>
    {
        // ── Propriétés ────────────────────────────────────────────────────────

        /// <summary>
        /// Nombre d'éléments actuellement dans la pile.
        /// Complexité : O(1) — c'est juste la lecture d'un compteur.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Indique si la pile ne contient aucun élément.
        /// Équivalent à (Count == 0), mais plus lisible dans le code.
        /// </summary>
        bool IsEmpty { get; }

        // ── Opérations principales ────────────────────────────────────────────

        /// <summary>
        /// Ajoute un élément au SOMMET de la pile.
        /// Complexité : O(1) amorti — quasi-instantané.
        /// Visualisation :
        ///   Avant : [C][B][A]  ← sommet = C
        ///   Après  : [D][C][B][A]  ← sommet = D
        /// </summary>
        void Push(T item);

        /// <summary>
        /// Retire ET retourne l'élément au SOMMET de la pile.
        /// Lève <see cref="InvalidOperationException"/> si la pile est vide.
        /// Complexité : O(1) amorti.
        /// Visualisation :
        ///   Avant : [D][C][B][A]  → retourne D
        ///   Après  : [C][B][A]
        /// </summary>
        T Pop();

        /// <summary>
        /// Retourne l'élément au SOMMET sans le retirer (lecture seule).
        /// Lève <see cref="InvalidOperationException"/> si la pile est vide.
        /// Complexité : O(1).
        /// Utile pour inspecter le prochain élément avant de décider de le retirer.
        /// </summary>
        T Peek();

        // ── Pattern Try* : variantes sans exception ───────────────────────────
        // Ces méthodes suivent le pattern standard .NET (comme int.TryParse).
        // Préférées dans les boucles où la pile peut souvent être vide.

        /// <summary>
        /// Tente de retirer le sommet.
        /// Retourne <c>false</c> (sans exception) si la pile est vide.
        /// </summary>
        /// <param name="result">Contient le sommet retiré, ou default(T) si la pile était vide.</param>
        bool TryPop(out T result);

        /// <summary>
        /// Tente de lire le sommet sans le retirer.
        /// Retourne <c>false</c> (sans exception) si la pile est vide.
        /// </summary>
        /// <param name="result">Contient le sommet lu, ou default(T) si la pile était vide.</param>
        bool TryPeek(out T result);

        // ── Affichage ─────────────────────────────────────────────────────────

        /// <summary>
        /// Affiche l'état complet de la pile dans la console.
        /// Utile pour déboguer et visualiser le contenu.
        /// </summary>
        void Display();
    }
}
