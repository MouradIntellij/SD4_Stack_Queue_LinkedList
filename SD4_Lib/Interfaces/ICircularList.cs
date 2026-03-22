namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  ICircularList<T>  —  Interface pour les listes circulaires    ║
    // ║                                                                  ║
    // ║  Spécificités de la liste circulaire :                          ║
    // ║  • Pas de null en fin de liste : le dernier pointe vers la tête.║
    // ║  • On garde un pointeur sur le DERNIER nœud (_tail) plutôt     ║
    // ║    que sur la tête : _tail.Next == tête, accès O(1) aux deux.  ║
    // ║  • Danger : sans précaution, un parcours peut boucler à l'infini║
    // ║    → toujours compter les nœuds ou comparer au point de départ. ║
    // ║                                                                  ║
    // ║  Cas d'usage :                                                  ║
    // ║  • Tourniquet de tâches (round-robin scheduler)                ║
    // ║  • Jeu de cartes circulaire (Hot Potato, Josephus)             ║
    // ║  • Buffer audio / vidéo (lecture en boucle)                    ║
    // ║  • Navigation circulaire (carrousel d'images)                  ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Interface pour les listes circulaires.
    /// Étend ILinkedList en ajoutant les opérations spécifiques à la circularité.
    /// </summary>
    public interface ICircularList<T> : ILinkedList<T>
    {
        /// <summary>
        /// Fait avancer le pointeur courant d'un cran (rotation).
        /// Complexité : O(1).
        /// Utile pour les parcours circulaires et le round-robin.
        /// </summary>
        void Rotate();

        /// <summary>
        /// Retourne la donnée du nœud courant (après une Rotate).
        /// Complexité : O(1).
        /// </summary>
        T Current { get; }
    }
}
