namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  QueueUtils  —  Utilitaires pour les files                     ║
    // ║                                                                  ║
    // ║  Le redimensionnement d'une file est plus délicat que celui     ║
    // ║  d'une pile, car le tableau interne est circulaire :            ║
    // ║                                                                  ║
    // ║  Exemple — tableau [D][E][ ][ ][B][C], front=4, rear=1         ║
    // ║  (ordre logique : B→C→D→E, mais physiquement enroulé)          ║
    // ║                                                                  ║
    // ║  On ne peut pas simplement copier avec Array.Copy :             ║
    // ║  il faut d'abord "dérouler" le tableau pour que les éléments   ║
    // ║  soient contigus de l'index 0 au nouvel tableau.                ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Utilitaires statiques pour la gestion des tableaux circulaires des files.
    /// </summary>
    public static class QueueUtils
    {
        /// <summary>
        /// Redimensionne un tableau circulaire en "déroulant" les éléments
        /// pour les placer de façon contiguë depuis l'index 0.
        ///
        /// Fonctionnement :
        ///   Segment 1 : éléments de front jusqu'à la fin du tableau
        ///               (ou jusqu'à rear si pas d'enroulement).
        ///   Segment 2 : éléments du début du tableau jusqu'à rear
        ///               (seulement si enroulement, c.-à-d. rear &lt; front).
        ///
        ///   Avant (cap=6, front=4, rear=2, count=4) :
        ///     Index :   [0][1][2][3][4][5]
        ///     Données : [E][ ][F][ ][C][D]  ← ordre logique : C D E F
        ///
        ///   Après  (cap=12, front=0) :
        ///     Index :   [0][1][2][3][ ][ ][ ]...
        ///     Données : [C][D][E][F]             ← order logique préservé, contigu
        ///
        /// Complexité : O(n) temps et espace.
        /// </summary>
        /// <param name="source">Tableau circulaire source.</param>
        /// <param name="front">Index du premier élément (tête de file).</param>
        /// <param name="count">Nombre d'éléments actifs.</param>
        /// <param name="newCapacity">Nouvelle capacité (doit être > count).</param>
        public static T[] ResizeCircular<T>(T[] source, int front, int count, int newCapacity)
        {
            if (newCapacity <= 0)
                throw new ArgumentException("La capacité doit être > 0.", nameof(newCapacity));
            if (newCapacity < count)
                throw new ArgumentException(
                    $"Nouvelle capacité ({newCapacity}) < nombre d'éléments ({count}).");

            T[] dest = new T[newCapacity];
            int cap  = source.Length;

            if (count == 0) return dest; // File vide : rien à copier

            // Segment 1 : de front jusqu'à la fin du tableau (ou count éléments)
            int seg1 = Math.Min(count, cap - front);
            Array.Copy(source, front, dest, 0, seg1);

            // Segment 2 : début du tableau (si enroulement)
            int seg2 = count - seg1;
            if (seg2 > 0)
                Array.Copy(source, 0, dest, seg1, seg2);

            // Après la copie : front = 0, les éléments sont contigus
            return dest;
        }
    }
}
