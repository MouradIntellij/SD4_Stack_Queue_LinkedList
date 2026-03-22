namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  ILinkedList<T>  —  Interface commune à toutes les listes       ║
    // ║                                                                  ║
    // ║  TABLEAU vs LISTE CHAÎNÉE — tableau des complexités             ║
    // ║  ┌────────────────────┬───────────┬────────────────┐           ║
    // ║  │ Opération          │ Tableau   │ Liste chaînée  │           ║
    // ║  ├────────────────────┼───────────┼────────────────┤           ║
    // ║  │ Accès par index    │ O(1) ✓✓  │ O(n) ✗         │           ║
    // ║  │ Recherche valeur   │ O(n)      │ O(n)           │           ║
    // ║  │ Insert en tête     │ O(n) ✗    │ O(1) ✓✓        │           ║
    // ║  │ Insert en queue    │ O(1)*     │ O(1)** ✓✓      │           ║
    // ║  │ Insert au milieu   │ O(n) ✗    │ O(n)+O(1)      │           ║
    // ║  │ Suppression tête   │ O(n) ✗    │ O(1) ✓✓        │           ║
    // ║  │ Mémoire            │ contiguë  │ dispersée+ptrs │           ║
    // ║  └────────────────────┴───────────┴────────────────┘           ║
    // ║  * amorti si dynamique  ** si on garde un pointeur tail         ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Interface commune à toutes les listes chaînées.
    /// </summary>
    public interface ILinkedList<T>
    {
        /// <summary>Nombre d'éléments dans la liste. O(1).</summary>
        int Count { get; }

        /// <summary>Vrai si la liste ne contient aucun nœud.</summary>
        bool IsEmpty { get; }

        // ── Insertions ────────────────────────────────────────────────────────

        /// <summary>
        /// Insère un élément EN TÊTE de liste.
        /// Complexité : O(1) — on crée un nœud et on rébranche le head.
        /// Visualisation : [new|→head] devient la nouvelle tête.
        /// </summary>
        void AddFirst(T item);

        /// <summary>
        /// Insère un élément EN QUEUE de liste.
        /// Complexité : O(1) si on maintient un pointeur tail,
        ///              O(n) sinon (parcourir jusqu'au dernier).
        /// </summary>
        void AddLast(T item);

        /// <summary>
        /// Insère un élément APRÈS le premier nœud dont la donnée = afterValue.
        /// Complexité : O(n) pour trouver le nœud + O(1) pour insérer.
        /// Lève InvalidOperationException si afterValue est introuvable.
        /// </summary>
        void AddAfter(T afterValue, T item);

        // ── Suppressions ──────────────────────────────────────────────────────

        /// <summary>
        /// Supprime et retourne le premier élément.
        /// Complexité : O(1).
        /// Lève InvalidOperationException si la liste est vide.
        /// </summary>
        T RemoveFirst();

        /// <summary>
        /// Supprime et retourne le dernier élément.
        /// Complexité : O(1) pour liste doublement chaînée (avec tail),
        ///              O(n) pour liste simplement chaînée.
        /// Lève InvalidOperationException si la liste est vide.
        /// </summary>
        T RemoveLast();

        /// <summary>
        /// Supprime la première occurrence de la valeur donnée.
        /// Complexité : O(n) — parcours jusqu'à trouver la valeur.
        /// Retourne true si supprimé, false si introuvable.
        /// </summary>
        bool Remove(T item);

        // ── Recherche / Lecture ───────────────────────────────────────────────

        /// <summary>
        /// Vérifie si la valeur est présente dans la liste.
        /// Complexité : O(n).
        /// </summary>
        bool Contains(T item);

        /// <summary>
        /// Retourne le premier élément sans le retirer.
        /// Complexité : O(1).
        /// </summary>
        T PeekFirst();

        /// <summary>
        /// Retourne le dernier élément sans le retirer.
        /// Complexité : O(1) avec tail, O(n) sans.
        /// </summary>
        T PeekLast();

        // ── Affichage ─────────────────────────────────────────────────────────

        /// <summary>Affiche la liste dans la console (tête → queue).</summary>
        void Display();
    }
}
