using System.Collections;


namespace SD4_Lib
{
    // ╔═════════════════════════════════════════════════════════════════╗
    // ║  DynamicStack<T>  —  Pile à taille DYNAMIQUE sur tableau        ║
    // ║                                                                 ║
    // ║  Stratégie de redimensionnement :                               ║
    // ║    • Push quand plein  → capacité × 2   (doublement)            ║
    // ║    • Pop quand ≤ 25%   → capacité ÷ 2   (réduction)             ║
    // ║      (jamais sous DefaultCapacity = 4)                          ║
    // ║                                                                 ║
    // ║  Pourquoi doubler et non +1 ?                                   ║
    // ║  Si on ajoutait +1 à chaque fois, chaque Push copierait tout    ║
    // ║  le tableau → O(n) par Push → O(n²) pour n Pushes.              ║
    // ║  En doublant, le coût total de N Pushes reste O(N) en tout      ║
    // ║  (analyse amortie) → O(1) amorti par Push.                      ║
    // ║                                                                 ║
    // ║  Visualisation des redimensionnements :                         ║
    // ║    Capacité : 4 → Push×4 → 8 → Push×4 → 16 → ...                ║
    // ║    Réduction : 16 → Pop×12 (reste 4 ≤ 25%) → 8 → ...            ║
    // ╚═════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Pile LIFO à taille dynamique, implémentée sur un tableau redimensionnable.
    /// Complexité amortie O(1) pour Push et Pop.
    /// </summary>
    public class DynamicStack<T> : IStackDynamicInterface<T>, IEnumerable<T>
    { 
        // ── Constantes ────────────────────────────────────────────────────────

        /// <summary>Capacité initiale et plancher minimal lors des réductions.</summary>
        private const int DefaultCapacity = 4;

        /// <summary>
        /// Seuil de réduction : si Count ≤ 25% de Capacity, on réduit de moitié.
        /// Évite le "thrashing" (agrandir/réduire en alternance).
        /// </summary>
        private const double ShrinkThreshold = 0.25;

        // ── Attributs privés ──────────────────────────────────────────────────

        /// <summary>Tableau interne redimensionné automatiquement.</summary>
        private T[] _data;

        /// <summary>Index du sommet. -1 = pile vide.</summary>
        private int _top;

        // ── Constructeur ──────────────────────────────────────────────────────

        /// <summary>
        /// Crée une pile dynamique vide avec la capacité initiale par défaut (4).
        /// </summary>
        public DynamicStack()
        {
            _data = new T[DefaultCapacity]; // Commence petit, grandira au besoin
            _top  = -1;
        }

        // ── Propriétés ────────────────────────────────────────────────────────

        public int  Count    => _top + 1;
        public int  Capacity => _data.Length; // Capacity = taille ACTUELLE du tableau interne
        public bool IsEmpty  => _top == -1;

        // ── Push : O(1) amorti ────────────────────────────────────────────────

        /// <summary>
        /// Ajoute un élément au sommet.
        /// Si le tableau est plein, sa capacité est doublée avant l'insertion.
        ///
        /// Complexité amortie :
        ///   La plupart des Push sont O(1).
        ///   Occasionnellement, un redimensionnement O(n) se produit,
        ///   mais si on divise ce coût sur toutes les insertions,
        ///   la moyenne reste O(1) par opération.
        /// </summary>
        public void Push(T item)
        {
            // Redimensionnement si le tableau est plein
            if (Count == Capacity)
            {
                // Doublement : stratégie amortie O(1)
                _data = StackUtils.Resize(_data, Capacity * 2);
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"  [DynamicStack] Agrandissement : {Capacity / 2} → {Capacity}");
                Console.ResetColor();
            }

            _data[++_top] = item;
        }

        // ── Pop : O(1) amorti ─────────────────────────────────────────────────

        /// <summary>
        /// Retire et retourne le sommet.
        /// Si Count descend à ≤ 25% de Capacity, la capacité est divisée par deux
        /// (plancher : DefaultCapacity).
        ///
        /// Pourquoi réduire à 25% et pas 50% ?
        /// Si on réduisait à 50%, un Pop immédiatement suivi d'un Push
        /// déclencherait à nouveau un agrandissement → "thrashing".
        /// En attendant 25%, on crée une zone tampon de 50%-25% = 25%
        /// qui absorbe les alternances Push/Pop sans redimensionnement.
        /// </summary>
        /// <exception cref="InvalidOperationException">Si la pile est vide.</exception>
        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Pile vide : aucun élément à retirer.");

            T item      = _data[_top];
            _data[_top] = default!; // Libère la référence pour le GC
            _top--;

            // Réduction : on vérifie si la pile est trop peu remplie
            int halfCapacity = Capacity / 2;
            if (Count <= (int)(Capacity * ShrinkThreshold)
                && halfCapacity >= DefaultCapacity)
            {
                _data = StackUtils.Resize(_data, halfCapacity);
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"  [DynamicStack] Réduction : {halfCapacity * 2} → {halfCapacity}");
                Console.ResetColor();
            }

            return item;
        }

        // ── Peek : O(1) ───────────────────────────────────────────────────────

        /// <summary>Retourne le sommet sans le retirer. Complexité O(1).</summary>
        /// <exception cref="InvalidOperationException">Si la pile est vide.</exception>
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Pile vide : aucun élément à lire.");

            return _data[_top];
        }

        // ── TryPop / TryPeek ─────────────────────────────────────────────────

        public bool TryPop(out T result)
        {
            if (IsEmpty) { result = default!; return false; }
            result = Pop();
            return true;
        }

        public bool TryPeek(out T result)
        {
            if (IsEmpty) { result = default!; return false; }
            result = _data[_top];
            return true;
        }

        // ── IEnumerable<T> ────────────────────────────────────────────────────

        /// <summary>Itère du sommet vers la base.</summary>
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = _top; i >= 0; i--)
                yield return _data[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // ── Display ───────────────────────────────────────────────────────────

        public void Display()
        {
            Console.Write($"DynamicStack<{typeof(T).Name}> — Count={Count}, Capacity={Capacity} : ");

            if (IsEmpty)
            {
                Console.WriteLine("[vide]");
                return;
            }

            for (int i = _top; i >= 0; i--)
                Console.Write(_data[i] + " ");

            Console.WriteLine(" ← sommet à gauche");
        }
    }
}
