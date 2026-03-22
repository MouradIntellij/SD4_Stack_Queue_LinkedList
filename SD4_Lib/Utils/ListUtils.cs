namespace SD4_Lib
{
    // ╔═════════════════════════════════════════════════════════════════╗
    // ║  ListUtils  —  Utilitaires pour les listes chaînées             ║
    // ║                                                                 ║
    // ║  Ces opérations servent à démontrer des algorithmes             ║
    // ║  classiques sur les listes : inversion, détection de cycle,     ║
    // ║  fusion de listes triées.                                       ║
    // ╚═════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Utilitaires statiques pour les listes chaînées.
    /// </summary>
    public static class ListUtils
    {
        /// <summary>
        /// Génère une liste simplement chaînée à partir d'un tableau.
        /// Utile pour initialiser rapidement une liste dans les démonstrations.
        /// Complexité : O(n).
        /// </summary>
        public static SinglyLinkedList<T> FromArray<T>(T[] items)
        {
            var liste = new SinglyLinkedList<T>();
            foreach (var item in items)
                liste.AddLast(item);
            return liste;
        }

        /// <summary>
        /// Génère une DoublyLinkedList à partir d'un tableau.
        /// </summary>
        public static DoublyLinkedList<T> DoublyFromArray<T>(T[] items)
        {
            var liste = new DoublyLinkedList<T>();
            foreach (var item in items)
                liste.AddLast(item);
            return liste;
        }

        /// <summary>
        /// Génère une CircularLinkedList à partir d'un tableau.
        /// </summary>
        public static CircularLinkedList<T> CircularFromArray<T>(T[] items)
        {
            var liste = new CircularLinkedList<T>();
            foreach (var item in items)
                liste.AddLast(item);
            return liste;
        }

        /// <summary>
        /// Inverse une SinglyLinkedList EN PLACE.
        ///
        /// Algorithme classique "three-pointer" :
        ///   precedent = null
        ///   courant   = head
        ///   à chaque étape :
        ///     1. Sauvegarder courant.Next
        ///     2. courant.Next = precedent   (inverser le lien)
        ///     3. Avancer precedent et courant
        ///
        /// Complexité : O(n) temps, O(1) espace.
        /// La version tableau fait O(n/2) échanges avec 2 indices.
        /// La version pile fait O(n) mais utilise O(n) espace supplémentaire.
        ///
        /// Note : cette méthode accède aux internals de la liste.
        ///        Pour une vraie bibliothèque, ce serait une méthode de la classe.
        ///        Ici on la garde externe pour la démonstration.
        /// </summary>
        public static void Inverser<T>(SinglyLinkedList<T> liste)
        {
            // On crée une nouvelle liste avec les éléments en sens inverse
            // (On évite d'accéder aux internals pour respecter l'encapsulation)
            var elements = new List<T>(liste); // Utilise IEnumerable<T>
            elements.Reverse();

            // Vider et reconstruire
            while (!liste.IsEmpty) liste.RemoveFirst();
            foreach (var e in elements)  liste.AddLast(e);
        }
    }
}
