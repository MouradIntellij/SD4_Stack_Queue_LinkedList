using System.Collections;


namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  SinglyLinkedList<T>  —  Liste SIMPLEMENT chaînée              ║
    // ║                                                                  ║
    // ║  Structure interne :                                            ║
    // ║    _head → [A|→] → [B|→] → [C|→] → [D|null]  ← _tail         ║
    // ║                                                                  ║
    // ║  On maintient DEUX pointeurs :                                  ║
    // ║    _head : 1er nœud → AddFirst, RemoveFirst en O(1)            ║
    // ║    _tail : dernier nœud → AddLast en O(1)                      ║
    // ║                                                                  ║
    // ║  Limitation : RemoveLast est O(n) car on n'a pas de Prev.      ║
    // ║  C'est le principal avantage de la liste doublement chaînée.   ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Liste simplement chaînée générique.
    /// Implémente <see cref="ILinkedList{T}"/> et <see cref="IEnumerable{T}"/>.
    /// </summary>
    public class SinglyLinkedList<T> : ILinkedList<T>, IEnumerable<T>
    {
        // ── Attributs privés ──────────────────────────────────────────────────

        /// <summary>Premier nœud (tête). null si liste vide.</summary>
        private SinglyNode<T>? _head;

        /// <summary>Dernier nœud (queue). null si liste vide.</summary>
        private SinglyNode<T>? _tail;

        /// <summary>Compteur d'éléments (évite un O(n) pour Count).</summary>
        private int _count;

        // ── Propriétés ────────────────────────────────────────────────────────

        public int  Count   => _count;
        public bool IsEmpty => _head == null;

        // ── AddFirst : O(1) ───────────────────────────────────────────────────

        /// <summary>
        /// Insère un nouveau nœud EN TÊTE.
        ///
        /// Avant : _head→[B]→[C]→null
        /// Étapes :
        ///   1. Créer newNode([A]).
        ///   2. newNode.Next = _head  (A pointe vers l'ancienne tête)
        ///   3. _head = newNode       (A devient la nouvelle tête)
        ///   4. Si liste était vide : _tail = newNode aussi.
        /// Après  : _head→[A]→[B]→[C]→null
        ///
        /// Complexité : O(1).
        /// </summary>
        public void AddFirst(T item)
        {
            var node = new SinglyNode<T>(item);

            if (IsEmpty)
            {
                _head = _tail = node; // Premier et seul nœud
            }
            else
            {
                node.Next = _head; // Nouvel élément pointe vers l'ancienne tête
                _head     = node;  // La tête avance
            }
            _count++;
        }

        // ── AddLast : O(1) ────────────────────────────────────────────────────

        /// <summary>
        /// Insère un nouveau nœud EN QUEUE.
        ///
        /// Avant : _head→[A]→[B]→[C]  ← _tail
        /// Étapes :
        ///   1. Créer newNode([D]).
        ///   2. _tail.Next = newNode  (l'ancien dernier pointe vers D)
        ///   3. _tail = newNode       (D devient le nouveau dernier)
        /// Après  : _head→[A]→[B]→[C]→[D]  ← _tail
        ///
        /// Complexité : O(1) grâce au pointeur _tail.
        /// </summary>
        public void AddLast(T item)
        {
            var node = new SinglyNode<T>(item);

            if (IsEmpty)
            {
                _head = _tail = node;
            }
            else
            {
                _tail!.Next = node; // L'ancien dernier pointe vers le nouveau
                _tail       = node; // Le nouveau devient le dernier
            }
            _count++;
        }

        // ── AddAfter : O(n) ───────────────────────────────────────────────────

        /// <summary>
        /// Insère un nœud après le premier nœud contenant afterValue.
        ///
        /// Étapes :
        ///   1. Parcourir jusqu'à trouver afterValue → O(n).
        ///   2. Créer newNode.
        ///   3. newNode.Next = courant.Next
        ///   4. courant.Next = newNode
        ///   (Si courant == _tail, mettre à jour _tail aussi.)
        ///
        /// Complexité : O(n) recherche + O(1) insertion = O(n).
        /// </summary>
        public void AddAfter(T afterValue, T item)
        {
            var courant = _head;

            while (courant != null)
            {
                if (EqualityComparer<T>.Default.Equals(courant.Data, afterValue))
                {
                    var node    = new SinglyNode<T>(item);
                    node.Next   = courant.Next; // Rebrancher : nouveau → ancien suivant
                    courant.Next = node;        // Rebrancher : trouvé → nouveau

                    if (courant == _tail)       // Cas spécial : insertion après le dernier
                        _tail = node;

                    _count++;
                    return;
                }
                courant = courant.Next;
            }

            throw new InvalidOperationException($"Valeur '{afterValue}' introuvable.");
        }

        // ── RemoveFirst : O(1) ────────────────────────────────────────────────

        /// <summary>
        /// Supprime et retourne le premier élément.
        ///
        /// Étapes :
        ///   1. Sauvegarder _head.Data.
        ///   2. _head = _head.Next  (la tête avance d'un cran)
        ///   3. Si la liste est maintenant vide : _tail = null aussi.
        ///
        /// Complexité : O(1).
        /// </summary>
        public T RemoveFirst()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Liste vide : aucun élément à retirer.");

            T data = _head!.Data;
            _head  = _head.Next;         // Avancer la tête
            if (_head == null) _tail = null; // Liste devenue vide
            _count--;
            return data;
        }

        // ── RemoveLast : O(n) ─────────────────────────────────────────────────

        /// <summary>
        /// Supprime et retourne le dernier élément.
        ///
        /// Limite de la liste simplement chaînée :
        /// On doit parcourir toute la liste pour trouver l'avant-dernier
        /// (car on n'a pas de Prev). Puis : avantDernier.Next = null.
        ///
        /// Complexité : O(n). → La liste doublement chaînée fait O(1).
        /// </summary>
        public T RemoveLast()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Liste vide.");

            T data;

            if (_head == _tail) // Un seul élément
            {
                data = _head!.Data;
                _head = _tail = null;
            }
            else
            {
                // Parcourir jusqu'à l'avant-dernier : O(n)
                var courant = _head;
                while (courant!.Next != _tail)
                    courant = courant.Next;

                data          = _tail!.Data;
                courant.Next  = null; // Couper le dernier
                _tail         = courant; // L'avant-dernier devient la nouvelle queue
            }

            _count--;
            return data;
        }

        // ── Remove(value) : O(n) ─────────────────────────────────────────────

        /// <summary>
        /// Supprime la première occurrence de item.
        ///
        /// Cas 1 : item est en tête → RemoveFirst().
        /// Cas 2 : item est ailleurs → trouver le prédécesseur, rebrancher.
        ///   precedent.Next = courant.Next
        ///
        /// Complexité : O(n).
        /// </summary>
        public bool Remove(T item)
        {
            if (IsEmpty) return false;

            // Cas 1 : la tête correspond
            if (EqualityComparer<T>.Default.Equals(_head!.Data, item))
            {
                RemoveFirst();
                return true;
            }

            // Cas 2 : chercher dans le reste de la liste
            var precedent = _head;
            var courant   = _head.Next;

            while (courant != null)
            {
                if (EqualityComparer<T>.Default.Equals(courant.Data, item))
                {
                    precedent!.Next = courant.Next; // Court-circuiter courant
                    if (courant == _tail) _tail = precedent; // Mise à jour tail si besoin
                    _count--;
                    return true;
                }
                precedent = courant;
                courant   = courant.Next;
            }

            return false; // Introuvable
        }

        // ── Contains : O(n) ──────────────────────────────────────────────────

        public bool Contains(T item)
        {
            var courant = _head;
            while (courant != null)
            {
                if (EqualityComparer<T>.Default.Equals(courant.Data, item)) return true;
                courant = courant.Next;
            }
            return false;
        }

        // ── Peek ─────────────────────────────────────────────────────────────

        public T PeekFirst()
        {
            if (IsEmpty) throw new InvalidOperationException("Liste vide.");
            return _head!.Data;
        }

        public T PeekLast()
        {
            if (IsEmpty) throw new InvalidOperationException("Liste vide.");
            return _tail!.Data;
        }

        // ── IEnumerable<T> ────────────────────────────────────────────────────

        /// <summary>Itère de la tête vers la queue.</summary>
        public IEnumerator<T> GetEnumerator()
        {
            var courant = _head;
            while (courant != null)
            {
                yield return courant.Data;
                courant = courant.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // ── Display ───────────────────────────────────────────────────────────

        public void Display()
        {
            Console.Write($"SinglyLinkedList<{typeof(T).Name}> (Count={Count}) : ");
            if (IsEmpty) { Console.WriteLine("[vide]"); return; }

            var courant = _head;
            while (courant != null)
            {
                Console.Write(courant.Data);
                Console.Write(courant.Next != null ? " → " : " → null");
                courant = courant.Next;
            }
            Console.WriteLine();
        }
    }
}
