namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  StackUtils  —  Classe utilitaire STATIQUE                     ║
    // ║                                                                 ║
    // ║  Pourquoi une classe statique ?                                 ║
    // ║  • Elle ne contient que des méthodes sans état (pas d'attributs║
    // ║    d'instance). Pas besoin de créer un objet pour l'utiliser.  ║
    // ║  • Principe SRP (Single Responsibility) : la logique de        ║
    // ║    redimensionnement est isolée ici, pas éparpillée dans       ║
    // ║    DynamicStack<T>.                                            ║
    // ║  • Réutilisable plus tard pour les files (Queue) et les        ║
    // ║    listes chaînées dynamiques.                                  ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Utilitaires statiques pour la gestion des tableaux internes des piles.
    /// </summary>
    public static class StackUtils
    {
        /// <summary>
        /// Redimensionne un tableau vers une nouvelle capacité (agrandissement OU réduction).
        ///
        /// Fonctionnement :
        ///   1. Crée un NOUVEAU tableau de taille newCapacity.
        ///   2. Copie les éléments du tableau source (jusqu'à min(source, new)).
        ///   3. Retourne le nouveau tableau.
        ///   (L'ancien tableau sera récupéré par le GC — Garbage Collector.)
        ///
        /// Lors d'une RÉDUCTION : seuls les <c>Math.Min(stack.Length, newCapacity)</c>
        /// premiers éléments sont copiés. L'appelant doit s'assurer qu'aucun élément
        /// actif n'est tronqué.
        ///
        /// Complexité spatiale : O(n) — on crée un nouveau tableau de taille n.
        /// Complexité temporelle : O(n) — on copie n éléments.
        /// </summary>
        /// <typeparam name="T">Type des éléments.</typeparam>
        /// <param name="stack">Tableau source à redimensionner.</param>
        /// <param name="newCapacity">Nouvelle taille souhaitée (doit être > 0).</param>
        /// <returns>Nouveau tableau redimensionné avec les éléments copiés.</returns>
        /// <exception cref="ArgumentException">Si newCapacity ≤ 0.</exception>
        public static T[] Resize<T>(T[] stack, int newCapacity)
        {
            // Validation : une capacité nulle ou négative n'a pas de sens
            if (newCapacity <= 0)
                throw new ArgumentException("La capacité doit être supérieure à 0.", nameof(newCapacity));

            // Création du nouveau tableau (initialisé à default(T) par .NET)
            T[] newStack = new T[newCapacity];

            // Nombre d'éléments à copier :
            //   - Si agrandissement (newCapacity > stack.Length) → copie TOUT le tableau source.
            //   - Si réduction   (newCapacity < stack.Length) → copie seulement newCapacity éléments.
            int elementsToCopy = Math.Min(stack.Length, newCapacity);
            Array.Copy(stack, newStack, elementsToCopy);

            return newStack;
        }
    }
}
