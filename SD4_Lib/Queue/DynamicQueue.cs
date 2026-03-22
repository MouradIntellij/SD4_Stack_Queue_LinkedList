using System.Collections;


namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  DynamicQueue<T>  —  File FIFO circulaire à taille dynamique   ║
    // ║                                                                  ║
    // ║  Même stratégie que DynamicStack :                              ║
    // ║    • Enqueue quand plein  → capacité × 2                       ║
    // ║    • Dequeue quand ≤ 25%  → capacité ÷ 2 (plancher = 4)       ║
    // ║                                                                  ║
    // ║  Subtilité du redimensionnement circulaire :                    ║
    // ║  Avant de redimensionner, QueueUtils.ResizeCircular "déroule"  ║
    // ║  le tableau pour remettre front à l'index 0.                   ║
    // ║                                                                  ║
    // ║  Exemple de déroulement :                                       ║
    // ║    Avant : [D][E][ ][ ][B][C]  front=4, rear=2                 ║
    // ║    Après  : [B][C][D][E][ ][ ][ ]...  front=0                  ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// File FIFO circulaire à taille dynamique.
    /// Complexité amortie O(1) pour Enqueue et Dequeue.
    /// </summary>
    public class DynamicQueue<T> : IQueue<T>, IEnumerable<T>
    {
        // ── Constantes ────────────────────────────────────────────────────────

        private const int    DefaultCapacity = 4;
        private const double ShrinkThreshold = 0.25; // Réduire à 25% de remplissage

        // ── Attributs privés ──────────────────────────────────────────────────

        private T[] _data;
        private int _front; // Index tête (Dequeue)
        private int _rear;  // Index queue (Enqueue)
        private int _count;

        // ── Constructeur ──────────────────────────────────────────────────────

        public DynamicQueue()
        {
            _data  = new T[DefaultCapacity];
            _front = 0;
            _rear  = 0;
            _count = 0;
        }

        // ── Propriétés ────────────────────────────────────────────────────────

        public int  Count    => _count;
        public int  Capacity => _data.Length;
        public bool IsEmpty  => _count == 0;

        // ── Enqueue : O(1) amorti ─────────────────────────────────────────────

        /// <summary>
        /// Ajoute un élément à l'arrière. Redimensionne si nécessaire.
        ///
        /// Après un redimensionnement, front est remis à 0 et les éléments
        /// sont contigus depuis l'index 0 (grâce à QueueUtils.ResizeCircular).
        /// </summary>
        public void Enqueue(T item)
        {
            if (_count == Capacity)
            {
                // Doublement + déroulement du tableau circulaire
                int newCap = Capacity * 2;
                _data  = QueueUtils.ResizeCircular(_data, _front, _count, newCap);
                _front = 0;
                _rear  = _count; // Les éléments sont maintenant aux index 0.._count-1
                LogRedim("Agrandissement", Capacity / 2, Capacity);
            }

            _data[_rear] = item;
            _rear        = (_rear + 1) % Capacity;
            _count++;
        }

        // ── Dequeue : O(1) amorti ─────────────────────────────────────────────

        /// <summary>
        /// Retire et retourne l'élément en tête.
        /// Réduit la capacité si le remplissage tombe à ≤ 25%.
        /// </summary>
        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("File vide : aucun élément à retirer.");

            T item        = _data[_front];
            _data[_front] = default!;
            _front        = (_front + 1) % Capacity;
            _count--;

            // Réduction si trop peu rempli
            int halfCap = Capacity / 2;
            if (_count <= (int)(Capacity * ShrinkThreshold)
                && halfCap >= DefaultCapacity)
            {
                _data  = QueueUtils.ResizeCircular(_data, _front, _count, halfCap);
                _front = 0;
                _rear  = _count;
                LogRedim("Réduction", Capacity * 2, halfCap);
            }

            return item;
        }

        // ── Peek : O(1) ───────────────────────────────────────────────────────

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

        // ── IEnumerable<T> ────────────────────────────────────────────────────

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++)
                yield return _data[(_front + i) % Capacity];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // ── Display ───────────────────────────────────────────────────────────

        public void Display()
        {
            Console.Write($"DynamicQueue<{typeof(T).Name}> — Count={Count}, Capacity={Capacity} : ");
            if (IsEmpty) { Console.WriteLine("[vide]"); return; }

            Console.Write("tête → ");
            foreach (T item in this)
                Console.Write($"{item} ");
            Console.WriteLine("← queue");
        }

        // ── Helper privé ──────────────────────────────────────────────────────

        private static void LogRedim(string type, int avant, int apres)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  [DynamicQueue] {type} : {avant} → {apres}");
            Console.ResetColor();
        }
    }
}
