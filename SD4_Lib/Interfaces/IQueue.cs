

namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  IQueue<T>  —  Interface générique commune à toutes les files   ║
    // ║                                                                  ║
    // ║  FILE vs PILE : la différence fondamentale                      ║
    // ║  ┌─────────────┬──────────────────┬──────────────────┐         ║
    // ║  │             │  Pile (Stack)     │  File (Queue)    │         ║
    // ║  ├─────────────┼──────────────────┼──────────────────┤         ║
    // ║  │ Ordre       │ LIFO             │ FIFO             │         ║
    // ║  │             │ Last In First Out │ First In First Out│        ║
    // ║  │ Ajout       │ sommet (Push)     │ arrière (Enqueue)│         ║
    // ║  │ Retrait     │ sommet (Pop)      │ avant   (Dequeue)│         ║
    // ║  │ Analogie    │ pile d'assiettes  │ file d'attente   │         ║
    // ║  └─────────────┴──────────────────┴──────────────────┘         ║
    // ║                                                                  ║
    // ║  Cas d'usage réels de la file (FIFO) :                          ║
    // ║  • File d'impression (le 1er document envoyé = 1er imprimé)    ║
    // ║  • Traitement de tâches (CPU scheduler, serveurs web)           ║
    // ║  • Parcours BFS (Breadth-First Search) d'un graphe             ║
    // ║  • Tampon de messages (message queue, Kafka, RabbitMQ)         ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Interface générique commune pour toutes les implémentations de file (FIFO).
    /// FIFO = First In, First Out : le premier élément ajouté est le premier retiré.
    /// </summary>
    /// <typeparam name="T">Type des éléments stockés dans la file.</typeparam>
    public interface IQueue<T>
    {
        // ── Propriétés ────────────────────────────────────────────────────────

        /// <summary>
        /// Nombre d'éléments actuellement dans la file.
        /// Complexité : O(1).
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Indique si la file ne contient aucun élément.
        /// </summary>
        bool IsEmpty { get; }

        // ── Opérations principales ────────────────────────────────────────────

        /// <summary>
        /// Ajoute un élément à l'ARRIÈRE de la file (enqueue = "mettre en file").
        /// Complexité : O(1) amorti.
        ///
        /// Visualisation :
        ///   Avant : [A][B][C]   avant=A, arrière=C
        ///   Enqueue(D) → [A][B][C][D]   avant=A, arrière=D
        /// </summary>
        void Enqueue(T item);

        /// <summary>
        /// Retire et retourne l'élément à l'AVANT de la file.
        /// Lève <see cref="InvalidOperationException"/> si la file est vide.
        /// Complexité : O(1).
        ///
        /// Visualisation :
        ///   Avant : [A][B][C][D]   → retourne A
        ///   Après  : [B][C][D]
        /// </summary>
        T Dequeue();

        /// <summary>
        /// Retourne l'élément à l'AVANT sans le retirer (lecture seule).
        /// Lève <see cref="InvalidOperationException"/> si la file est vide.
        /// Complexité : O(1).
        /// </summary>
        T Peek();

        // ── Pattern Try* ──────────────────────────────────────────────────────

        /// <summary>
        /// Tente de retirer l'élément en tête.
        /// Retourne false sans exception si la file est vide.
        /// </summary>
        bool TryDequeue(out T result);

        /// <summary>
        /// Tente de lire l'élément en tête sans le retirer.
        /// Retourne false sans exception si la file est vide.
        /// </summary>
        bool TryPeek(out T result);

        // ── Affichage ─────────────────────────────────────────────────────────

        /// <summary>Affiche l'état complet de la file dans la console.</summary>
        void Display();
    }
}
