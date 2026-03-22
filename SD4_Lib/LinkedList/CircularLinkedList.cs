using System.Collections;


namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  CircularLinkedList<T>  —  Liste CIRCULAIRE simplement chaînée  ║
    // ║                                                                  ║
    // ║  La différence avec SinglyLinkedList :                          ║
    // ║  • Le dernier nœud (_tail) pointe vers _head au lieu de null.  ║
    // ║  • On ne garde QUE _tail : _tail.Next == _head en O(1).        ║
    // ║    → AddFirst O(1) : newNode.Next = _tail.Next (= tête)        ║
    // ║    → AddLast  O(1) : newNode.Next = _tail.Next, _tail = newNode ║
    // ║                                                                  ║
    // ║  Représentation :                                               ║
    // ║       ┌───────────────────────────────┐                        ║
    // ║       ▼                               │                        ║
    // ║   [A|→] → [B|→] → [C|→] → [D|→]─────┘                        ║
    // ║    ↑head                    ↑tail                               ║
    // ║                                                                  ║
    // ║  Danger de la boucle infinie :                                  ║
    // ║  Un while(courant != null) bouclerait indéfiniment !           ║
    // ║  → Toujours utiliser un compteur ou comparer à la tête.        ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Liste circulaire simplement chaînée.
    /// Implémente <see cref="ICircularList{T}"/> qui étend <see cref="ILinkedList{T}"/>.
    /// </summary>
    public class CircularLinkedList<T> : ICircularList<T>, IEnumerable<T>
    {
        // ── Attributs privés ──────────────────────────────────────────────────

        /// <summary>
        /// On garde uniquement _tail.
        /// La tête = _tail.Next.
        /// Si _tail == null → liste vide.
        /// </summary>
        private SinglyNode<T>? _tail;

        /// <summary>Nœud courant pour la rotation (Rotate / Current).</summary>
        private SinglyNode<T>? _current;

        private int _count;

        // ── Propriétés ────────────────────────────────────────────────────────

        public int  Count   => _count;
        public bool IsEmpty => _tail == null;

        /// <summary>Raccourci vers la tête : _tail.Next (ou null si vide).</summary>
        private SinglyNode<T>? Head => _tail?.Next;

        // ── Current / Rotate ─────────────────────────────────────────────────

        /// <summary>
        /// Donnée du nœud courant.
        /// Initialement = tête. Avance avec Rotate().
        /// </summary>
        public T Current
        {
            get
            {
                if (IsEmpty) throw new InvalidOperationException("Liste vide.");
                return (_current ?? Head)!.Data;
            }
        }

        /// <summary>
        /// Avance le nœud courant d'un cran (sens tête → queue).
        /// Grâce à la circularité, on repasse automatiquement par la tête.
        /// Complexité : O(1).
        /// </summary>
        public void Rotate()
        {
            if (IsEmpty) throw new InvalidOperationException("Liste vide.");
            _current = (_current ?? Head)!.Next;
        }

        // ── AddFirst : O(1) ───────────────────────────────────────────────────

        /// <summary>
        /// Insère en tête.
        ///
        /// Avant : _tail→[D]→[A]→[B]→[C]→(back to D)
        ///   (tête = _tail.Next = A)
        ///
        /// Étapes :
        ///   1. Créer newNode([X]).
        ///   2. newNode.Next = _tail.Next  (X → ancienne tête)
        ///   3. _tail.Next   = newNode     (_tail → X = nouvelle tête)
        ///
        /// Après  : _tail→[D]→[X]→[A]→[B]→[C]→(back to D)
        ///
        /// Complexité : O(1) — pas besoin de parcourir.
        /// </summary>
        public void AddFirst(T item)
        {
            var node = new SinglyNode<T>(item);

            if (IsEmpty)
            {
                node.Next = node; // Pointe vers lui-même : liste à 1 élément
                _tail     = node;
            }
            else
            {
                node.Next  = _tail!.Next; // X → ancienne tête
                _tail.Next = node;        // _tail → X (X est la nouvelle tête)
            }
            _count++;
            _current = null; // Réinitialiser le curseur
        }

        // ── AddLast : O(1) ────────────────────────────────────────────────────

        /// <summary>
        /// Insère en queue.
        ///
        /// Étapes :
        ///   1. Même insertion qu'AddFirst (X devient la nouvelle tête).
        ///   2. Avancer _tail d'un cran : _tail = newNode.
        ///      (ainsi X est la queue ET _tail.Next = ancienne tête)
        ///
        /// Complexité : O(1).
        /// </summary>
        public void AddLast(T item)
        {
            AddFirst(item);         // Insérer en tête d'abord
            _tail = _tail!.Next;    // Reculer _tail d'un cran → X est maintenant la queue
        }

        // ── AddAfter : O(n) ───────────────────────────────────────────────────

        public void AddAfter(T afterValue, T item)
        {
            if (IsEmpty) throw new InvalidOperationException("Liste vide.");

            var courant = Head;
            int parcourus = 0;

            // Parcours circulaire : s'arrêter après _count nœuds pour éviter boucle infinie
            do
            {
                if (EqualityComparer<T>.Default.Equals(courant!.Data, afterValue))
                {
                    var node    = new SinglyNode<T>(item);
                    node.Next   = courant.Next;
                    courant.Next = node;
                    if (courant == _tail) _tail = node; // Mise à jour queue
                    _count++;
                    return;
                }
                courant = courant.Next;
                parcourus++;
            } while (parcourus < _count);

            throw new InvalidOperationException($"Valeur '{afterValue}' introuvable.");
        }

        // ── RemoveFirst : O(1) ────────────────────────────────────────────────

        /// <summary>
        /// Supprime et retourne le premier élément (tête = _tail.Next).
        ///
        /// Étapes :
        ///   1. Sauvegarder tête = _tail.Next.
        ///   2. _tail.Next = tête.Next  (sauter la tête)
        ///   3. Si taille = 1 : _tail = null.
        ///
        /// Complexité : O(1).
        /// </summary>
        public T RemoveFirst()
        {
            if (IsEmpty) throw new InvalidOperationException("Liste vide.");

            var tete = _tail!.Next!; // La tête actuelle
            T data   = tete.Data;

            if (_tail == tete)
            {
                _tail = null; // Dernier élément supprimé
            }
            else
            {
                _tail.Next = tete.Next; // _tail saute la tête
            }

            _count--;
            _current = null;
            return data;
        }

        // ── RemoveLast : O(n) ─────────────────────────────────────────────────

        /// <summary>
        /// Supprime et retourne le dernier élément.
        ///
        /// Limitation : liste simplement circulaire → doit trouver l'avant-dernier.
        /// Complexité : O(n).
        /// </summary>
        public T RemoveLast()
        {
            if (IsEmpty) throw new InvalidOperationException("Liste vide.");

            T data;

            if (_count == 1)
            {
                data = _tail!.Data;
                _tail = null;
            }
            else
            {
                // Parcourir pour trouver l'avant-dernier
                var courant = Head;
                for (int i = 0; i < _count - 2; i++)
                    courant = courant!.Next;

                data          = _tail!.Data;
                courant!.Next = Head;   // L'avant-dernier pointe vers la tête
                _tail         = courant; // L'avant-dernier devient la nouvelle queue
            }

            _count--;
            _current = null;
            return data;
        }

        // ── Remove(value) : O(n) ─────────────────────────────────────────────

        public bool Remove(T item)
        {
            if (IsEmpty) return false;

            var tete = Head;
            if (EqualityComparer<T>.Default.Equals(tete!.Data, item))
            {
                RemoveFirst();
                return true;
            }

            var precedent = tete;
            var courant   = tete.Next;
            int parcourus = 1;

            while (parcourus < _count)
            {
                if (EqualityComparer<T>.Default.Equals(courant!.Data, item))
                {
                    precedent!.Next = courant.Next;
                    if (courant == _tail) _tail = precedent;
                    _count--;
                    _current = null;
                    return true;
                }
                precedent = courant;
                courant   = courant!.Next;
                parcourus++;
            }
            return false;
        }

        // ── Contains / Peek ───────────────────────────────────────────────────

        public bool Contains(T item)
        {
            if (IsEmpty) return false;
            var courant = Head;
            for (int i = 0; i < _count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(courant!.Data, item)) return true;
                courant = courant.Next;
            }
            return false;
        }

        public T PeekFirst()
        {
            if (IsEmpty) throw new InvalidOperationException("Liste vide.");
            return Head!.Data;
        }

        public T PeekLast()
        {
            if (IsEmpty) throw new InvalidOperationException("Liste vide.");
            return _tail!.Data;
        }

        // ── IEnumerable<T> ────────────────────────────────────────────────────

        /// <summary>
        /// Itère exactement _count fois depuis la tête.
        /// Utilise le compteur pour ne pas boucler indéfiniment.
        /// </summary>
        public IEnumerator<T> GetEnumerator()
        {
            if (IsEmpty) yield break;
            var courant = Head;
            for (int i = 0; i < _count; i++)
            {
                yield return courant!.Data;
                courant = courant.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // ── Display ───────────────────────────────────────────────────────────

        public void Display()
        {
            Console.Write($"CircularLinkedList<{typeof(T).Name}> (Count={Count}) : ");
            if (IsEmpty) { Console.WriteLine("[vide]"); return; }

            var courant = Head;
            for (int i = 0; i < _count; i++)
            {
                Console.Write(courant!.Data);
                Console.Write(i < _count - 1 ? " → " : " → (tête)");
                courant = courant.Next;
            }
            Console.WriteLine();
        }
    }
}
