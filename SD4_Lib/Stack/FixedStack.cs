using System.Collections;

namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  FixedStack<T>  —  Pile à taille FIXE sur tableau              ║
    // ║                                                                 ║
    // ║  Idée centrale : un tableau alloué UNE SEULE FOIS à la        ║
    // ║  construction. Un indice _top indique le sommet.               ║
    // ║                                                                 ║
    // ║  Visualisation mémoire (capacité = 5, 3 éléments) :           ║
    // ║    Index :  [0]  [1]  [2]  [3]  [4]                           ║
    // ║    Données: [ A ][ B ][ C ][   ][   ]                         ║
    // ║    _top = 2  ↑ sommet                                          ║
    // ║                                                                 ║
    // ║  Avantages : simplicité, accès O(1), mémoire prévisible.       ║
    // ║  Inconvénients : taille fixe → InvalidOperationException       ║
    // ║                  si on Push sur une pile pleine.               ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Pile LIFO à taille fixe, implémentée sur un tableau.
    /// La capacité est définie à la construction et ne change jamais.
    /// Toutes les opérations principales sont O(1).
    /// </summary>
    /// <typeparam name="T">Type des éléments stockés.</typeparam>
    public class FixedStack<T> : IStackFixedInterface<T>, IEnumerable<T>
    {
        // ── Attributs privés ──────────────────────────────────────────────────

        /// <summary>
        /// Tableau interne de taille fixe.
        /// readonly = ne peut pas être réassigné après le constructeur.
        /// </summary>
        private readonly T[] _data;

        /// <summary>
        /// Index de l'élément au sommet.
        /// -1 signifie pile vide (aucun élément).
        /// Count = _top + 1
        /// </summary>
        private int _top;

        // ── Constructeur ──────────────────────────────────────────────────────

        /// <summary>
        /// Crée une pile à taille fixe avec la capacité spécifiée.
        /// </summary>
        /// <param name="capacity">Nombre maximal d'éléments. Doit être > 0.</param>
        /// <exception cref="ArgumentException">Si capacity ≤ 0.</exception>
        public FixedStack(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("La capacité doit être supérieure à 0.", nameof(capacity));

            Capacity = capacity;
            _data    = new T[capacity]; // Allocation unique : toute la mémoire est réservée ici
            _top     = -1;             // Pile vide au départ
        }

        // ── Propriétés ────────────────────────────────────────────────────────

        /// <summary>Nombre d'éléments présents. _top = -1 → Count = 0, _top = 0 → Count = 1, etc.</summary>
        public int  Count    => _top + 1;

        /// <summary>Capacité maximale définie à la construction. Immuable.</summary>
        public int  Capacity { get; }

        /// <summary>Vrai si _top == -1 (aucun élément).</summary>
        public bool IsEmpty  => _top == -1;

        /// <summary>Vrai si _top pointe sur le dernier index valide du tableau.</summary>
        public bool IsFull   => _top == Capacity - 1;

        // ── Push : O(1) ───────────────────────────────────────────────────────

        /// <summary>
        /// Ajoute un élément au sommet de la pile.
        ///
        /// Étapes :
        ///   1. Vérifier que la pile n'est pas pleine.
        ///   2. Incrémenter _top (pré-incrément ++_top).
        ///   3. Placer l'élément à l'index _top.
        ///
        /// Complexité temporelle : O(1) — opérations constantes.
        /// Complexité spatiale   : O(1) — aucune allocation supplémentaire.
        /// </summary>
        /// <exception cref="InvalidOperationException">Si la pile est pleine.</exception>
        public void Push(T item)
        {
            if (IsFull)
                throw new InvalidOperationException(
                    $"Pile pleine (capacité={Capacity}) : impossible d'ajouter un élément.");

            _data[++_top] = item; // ++_top : on incrémente D'ABORD, puis on assigne
        }

        // ── Pop : O(1) ────────────────────────────────────────────────────────

        /// <summary>
        /// Retire et retourne l'élément au sommet.
        ///
        /// Étapes :
        ///   1. Vérifier que la pile n'est pas vide.
        ///   2. Sauvegarder l'élément au sommet (_data[_top]).
        ///   3. Libérer la référence (important pour les types référence : aide le GC).
        ///   4. Décrémenter _top.
        ///   5. Retourner l'élément sauvegardé.
        ///
        /// Complexité temporelle : O(1).
        /// Complexité spatiale   : O(1).
        /// </summary>
        /// <exception cref="InvalidOperationException">Si la pile est vide.</exception>
        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Pile vide : aucun élément à retirer.");

            T item      = _data[_top]; // 1. Sauvegarde du sommet
            _data[_top] = default!;   // 2. Libère la référence pour le GC (important si T est une classe)
            _top--;                   // 3. Le sommet descend d'un cran
            return item;              // 4. Retourne l'élément retiré
        }

        // ── Peek : O(1) ───────────────────────────────────────────────────────

        /// <summary>
        /// Retourne l'élément au sommet SANS le retirer (lecture seule).
        /// Complexité : O(1).
        /// </summary>
        /// <exception cref="InvalidOperationException">Si la pile est vide.</exception>
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Pile vide : aucun élément à lire.");

            return _data[_top]; // Lecture directe, _top ne change pas
        }

        // ── TryPop / TryPeek : pattern sans exception ─────────────────────────

        /// <summary>
        /// Tente de retirer le sommet.
        /// Retourne false (sans exception) si la pile est vide.
        /// Pattern standard .NET : similaire à int.TryParse(string, out int).
        /// </summary>
        public bool TryPop(out T result)
        {
            if (IsEmpty) { result = default!; return false; }
            result = Pop();
            return true;
        }

        /// <summary>
        /// Tente de lire le sommet sans le retirer.
        /// Retourne false (sans exception) si la pile est vide.
        /// </summary>
        public bool TryPeek(out T result)
        {
            if (IsEmpty) { result = default!; return false; }
            result = _data[_top];
            return true;
        }

        // ── IEnumerable<T> : itération du sommet vers la base ─────────────────

        /// <summary>
        /// Itère du sommet (index le plus élevé) vers la base (index 0).
        /// Compatible foreach et LINQ.
        /// Le mot-clé yield return transforme cette méthode en générateur paresseux.
        /// </summary>
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = _top; i >= 0; i--)
                yield return _data[i]; // Retourne chaque élément sans copier tout le tableau
        }

        // Implémentation explicite de l'interface non-générique (requise par IEnumerable)
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // ── Display ───────────────────────────────────────────────────────────

        /// <summary>
        /// Affiche l'état complet de la pile dans la console.
        /// Format : [index] valeur, avec indication du sommet.
        /// </summary>
        public void Display()
        {
            Console.WriteLine($"FixedStack<{typeof(T).Name}> — Count={Count}/{Capacity}");

            if (IsEmpty)
            {
                Console.WriteLine("  [vide]");
                return;
            }

            for (int i = _top; i >= 0; i--)
            {
                string marker = (i == _top) ? "  ← sommet" : "";
                Console.WriteLine($"  [{i}] {_data[i]}{marker}");
            }
        }
    }
}
