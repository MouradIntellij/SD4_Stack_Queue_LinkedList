using System.Collections;

namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  FixedQueue<T>  —  File FIFO circulaire à taille fixe          ║
    // ║                                                                  ║
    // ║  Implémentation : TABLEAU CIRCULAIRE (Ring Buffer)              ║
    // ║                                                                  ║
    // ║  Deux pointeurs gèrent la file :                                ║
    // ║    _front : index du prochain élément à retirer (Dequeue)      ║
    // ║    _rear  : index où le prochain élément sera ajouté (Enqueue) ║
    // ║                                                                  ║
    // ║  L'astuce circulaire : (index + 1) % Capacity                  ║
    // ║  Quand on atteint la fin du tableau, on revient à l'index 0.   ║
    // ║                                                                  ║
    // ║  Évolution d'une file circulaire (cap=5) :                     ║
    // ║                                                                  ║
    // ║  Enqueue A,B,C :                                                ║
    // ║    [A][B][C][ ][ ]   front=0, rear=3, count=3                  ║
    // ║                                                                  ║
    // ║  Dequeue → A, Dequeue → B :                                    ║
    // ║    [ ][ ][C][ ][ ]   front=2, rear=3, count=1                  ║
    // ║                                                                  ║
    // ║  Enqueue D,E,F,G (G va en index 0 !) :                        ║
    // ║    [G][ ][C][D][E]   front=2, rear=1, count=4                  ║
    // ║    ↑ enroulement !                                               ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// File FIFO circulaire à taille fixe (ring buffer).
    /// Toutes les opérations sont O(1).
    /// </summary>
    public class FixedQueue<T> : IQueue<T>, IEnumerable<T>
    {
        // ── Attributs privés ──────────────────────────────────────────────────

        /// <summary>Tableau circulaire interne.</summary>
        private readonly T[] _data;

        /// <summary>Index du prochain élément à retirer (tête de file).</summary>
        private int _front;

        /// <summary>Index où le prochain élément sera inséré (queue de file).</summary>
        private int _rear;

        /// <summary>Nombre d'éléments actifs.</summary>
        private int _count;

        // ── Constructeur ──────────────────────────────────────────────────────

        /// <summary>
        /// Crée une file circulaire à taille fixe.
        /// </summary>
        /// <param name="capacity">Nombre maximal d'éléments. Doit être > 0.</param>
        public FixedQueue(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("La capacité doit être > 0.", nameof(capacity));

            Capacity = capacity;
            _data    = new T[capacity];
            _front   = 0;
            _rear    = 0;
            _count   = 0;
        }

        // ── Propriétés ────────────────────────────────────────────────────────

        public int  Count    => _count;
        public int  Capacity { get; }
        public bool IsEmpty  => _count == 0;
        public bool IsFull   => _count == Capacity;

        // ── Enqueue : O(1) ────────────────────────────────────────────────────

        /// <summary>
        /// Ajoute un élément à l'arrière de la file.
        ///
        /// Étapes :
        ///   1. Vérifier que la file n'est pas pleine.
        ///   2. Placer l'élément à _rear.
        ///   3. Avancer _rear de façon circulaire : (_rear + 1) % Capacity.
        ///   4. Incrémenter _count.
        ///
        /// Complexité : O(1).
        /// </summary>
        public void Enqueue(T item)
        {
            if (IsFull)
                throw new InvalidOperationException(
                    $"File pleine (capacité={Capacity}) : impossible d'ajouter un élément.");

            _data[_rear] = item;
            _rear        = (_rear + 1) % Capacity; // Avancement circulaire
            _count++;
        }

        // ── Dequeue : O(1) ────────────────────────────────────────────────────

        /// <summary>
        /// Retire et retourne l'élément en tête de file.
        ///
        /// Étapes :
        ///   1. Vérifier que la file n'est pas vide.
        ///   2. Sauvegarder _data[_front].
        ///   3. Libérer la référence (aide le GC).
        ///   4. Avancer _front de façon circulaire.
        ///   5. Décrémenter _count.
        ///
        /// Complexité : O(1).
        /// </summary>
        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("File vide : aucun élément à retirer.");

            T item        = _data[_front];
            _data[_front] = default!; // Libère la référence pour le GC
            _front        = (_front + 1) % Capacity; // Avancement circulaire
            _count--;
            return item;
        }

        // ── Peek : O(1) ───────────────────────────────────────────────────────

        /// <summary>
        /// Retourne l'élément en tête sans le retirer.
        /// Complexité : O(1).
        /// </summary>
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("File vide : aucun élément à lire.");

            return _data[_front];
        }

        // ── TryDequeue / TryPeek ─────────────────────────────────────────────

        public bool TryDequeue(out T result)
        {
            if (IsEmpty) { result = default!; return false; }
            result = Dequeue();
            return true;
        }

        public bool TryPeek(out T result)
        {
            if (IsEmpty) { result = default!; return false; }
            result = _data[_front];
            return true;
        }

        // ── IEnumerable<T> : de la tête vers la queue ─────────────────────────

        /// <summary>
        /// Itère de la tête (front) vers la queue (rear) sans modifier la file.
        /// Gère l'enroulement circulaire.
        /// </summary>
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++)
                yield return _data[(_front + i) % Capacity]; // Parcours circulaire
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // ── Display ───────────────────────────────────────────────────────────

        /// <summary>Affiche l'état logique de la file (tête → queue).</summary>
        public void Display()
        {
            Console.Write($"FixedQueue<{typeof(T).Name}> — Count={Count}/{Capacity} " +
                          $"[front={_front}, rear={_rear}] : ");

            if (IsEmpty) { Console.WriteLine("[vide]"); return; }

            Console.Write("tête → ");
            foreach (T item in this)
                Console.Write($"{item} ");
            Console.WriteLine("← queue");
        }
    }
}
