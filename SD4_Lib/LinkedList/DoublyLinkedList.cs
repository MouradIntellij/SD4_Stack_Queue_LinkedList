using System.Collections;
 

namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  DoublyLinkedList<T>  —  Liste DOUBLEMENT chaînée              ║
    // ║                                                                  ║
    // ║  Structure interne :                                            ║
    // ║  null ←[Prev|A|Next]⇄[Prev|B|Next]⇄[Prev|C|Next]→ null        ║
    // ║         ↑_head                             ↑_tail               ║
    // ║                                                                  ║
    // ║  Avantages sur simplement chaînée :                             ║
    // ║  • RemoveLast     : O(1) grâce à Prev (vs O(n) avant).         ║
    // ║  • Parcours arrière : O(n) depuis la queue.                    ║
    // ║  • Suppression d'un nœud connu : O(1) (pas besoin du prédéc.). ║
    // ║                                                                  ║
    // ║  Coût : chaque nœud stocke 2 références au lieu de 1.          ║
    // ║  En pratique, System.Collections.Generic.LinkedList<T> utilise ║
    // ║  une liste doublement chaînée.                                  ║
    // ╚══════════════════════════════════════════════════════════════════╝

    /// <summary>
    /// Liste doublement chaînée générique.
    /// Toutes les insertions et suppressions aux extrémités sont O(1).
    /// </summary>
    public class DoublyLinkedList<T> : ILinkedList<T>, IEnumerable<T>
    {
        // ── Attributs privés ──────────────────────────────────────────────────

        private DoublyNode<T>? _head;  // Premier nœud
        private DoublyNode<T>? _tail;  // Dernier nœud
        private int _count;

        // ── Propriétés ────────────────────────────────────────────────────────

        public int  Count   => _count;
        public bool IsEmpty => _head == null;

        // ── AddFirst : O(1) ───────────────────────────────────────────────────

        /// <summary>
        /// Insère en tête.
        ///
        /// Avant : null ←[B]⇄[C]→ null   _head=B, _tail=C
        /// Étapes :
        ///   1. Créer node(A).
        ///   2. node.Next = _head       (A → B)
        ///   3. _head.Prev = node       (B ← A)
        ///   4. _head = node            (A est la nouvelle tête)
        /// Après  : null ←[A]⇄[B]⇄[C]→ null
        ///
        /// Complexité : O(1).
        /// </summary>
        public void AddFirst(T item)
        {
            var node = new DoublyNode<T>(item);

            if (IsEmpty)
            {
                _head = _tail = node;
            }
            else
            {
                node.Next   = _head;  // A pointe vers l'ancienne tête
                _head!.Prev = node;   // L'ancienne tête pointe en arrière vers A
                _head       = node;   // A devient la nouvelle tête
            }
            _count++;
        }

        // ── AddLast : O(1) ────────────────────────────────────────────────────

        /// <summary>
        /// Insère en queue.
        ///
        /// Avant : null ←[A]⇄[B]→ null   _tail=B
        /// Étapes :
        ///   1. Créer node(C).
        ///   2. node.Prev = _tail       (C ← B)
        ///   3. _tail.Next = node       (B → C)
        ///   4. _tail = node            (C est la nouvelle queue)
        /// Après  : null ←[A]⇄[B]⇄[C]→ null
        ///
        /// Complexité : O(1).
        /// </summary>
        public void AddLast(T item)
        {
            var node = new DoublyNode<T>(item);

            if (IsEmpty)
            {
                _head = _tail = node;
            }
            else
            {
                node.Prev   = _tail;  // C ← B
                _tail!.Next = node;   // B → C
                _tail       = node;   // C est la nouvelle queue
            }
            _count++;
        }

        // ── AddAfter : O(n) ───────────────────────────────────────────────────

        /// <summary>
        /// Insère après le premier nœud contenant afterValue.
        ///
        /// La liste doublement chaînée permet de relier 4 liens au lieu de 2 :
        ///   courant ⇄ newNode ⇄ suivant
        ///
        /// Complexité : O(n) recherche + O(1) insertion.
        /// </summary>
        public void AddAfter(T afterValue, T item)
        {
            var courant = _head;

            while (courant != null)
            {
                if (EqualityComparer<T>.Default.Equals(courant.Data, afterValue))
                {
                    var node    = new DoublyNode<T>(item);
                    var suivant = courant.Next;

                    // Rebrancher les 4 liens
                    node.Prev    = courant; // nouveau ← courant
                    node.Next    = suivant; // nouveau → suivant

                    courant.Next = node;    // courant → nouveau

                    if (suivant != null)
                        suivant.Prev = node; // suivant ← nouveau
                    else
                        _tail = node;        // nouveau est la nouvelle queue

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
        /// Complexité : O(1).
        /// </summary>
        public T RemoveFirst()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Liste vide.");

            T data = _head!.Data;
            _head  = _head.Next;

            if (_head != null)
                _head.Prev = null; // Couper le lien retour
            else
                _tail = null;      // Liste devenue vide

            _count--;
            return data;
        }

        // ── RemoveLast : O(1) ─────────────────────────────────────────────────

        /// <summary>
        /// Supprime et retourne le dernier élément.
        ///
        /// Avantage clé de la liste doublement chaînée :
        ///   On accède directement à _tail.Prev → O(1).
        ///   La liste simplement chaînée devait parcourir tout → O(n).
        ///
        /// Étapes :
        ///   1. Sauvegarder _tail.Data.
        ///   2. _tail = _tail.Prev
        ///   3. _tail.Next = null  (couper le lien vers l'ancien dernier)
        ///
        /// Complexité : O(1).
        /// </summary>
        public T RemoveLast()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Liste vide.");

            T data = _tail!.Data;
            _tail  = _tail.Prev;

            if (_tail != null)
                _tail.Next = null; // Couper le lien vers l'ancien dernier
            else
                _head = null;      // Liste devenue vide

            _count--;
            return data;
        }

        // ── Remove(value) : O(n) ─────────────────────────────────────────────

        /// <summary>
        /// Supprime la première occurrence.
        /// Grâce à Prev, on n'a pas besoin de garder le prédécesseur
        /// séparément : courant.Prev est déjà accessible.
        ///
        /// Complexité : O(n) recherche.
        /// </summary>
        public bool Remove(T item)
        {
            var courant = _head;

            while (courant != null)
            {
                if (EqualityComparer<T>.Default.Equals(courant.Data, item))
                {
                    // Rebrancher les voisins
                    if (courant.Prev != null) courant.Prev.Next = courant.Next;
                    else _head = courant.Next; // courant était la tête

                    if (courant.Next != null) courant.Next.Prev = courant.Prev;
                    else _tail = courant.Prev; // courant était la queue

                    _count--;
                    return true;
                }
                courant = courant.Next;
            }
            return false;
        }

        // ── Contains / Peek ───────────────────────────────────────────────────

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

        // ── Itération arrière (bonus doublement chaînée) ──────────────────────

        /// <summary>
        /// Itère de la queue vers la tête.
        /// Possible uniquement grâce aux liens Prev — impossible en simplement chaînée.
        /// </summary>
        public IEnumerable<T> Reversed()
        {
            var courant = _tail;
            while (courant != null)
            {
                yield return courant.Data;
                courant = courant.Prev;
            }
        }

        // ── IEnumerable<T> ────────────────────────────────────────────────────

        public IEnumerator<T> GetEnumerator()
        {
            var courant = _head;
            while (courant != null) { yield return courant.Data; courant = courant.Next; }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // ── Display ───────────────────────────────────────────────────────────

        public void Display()
        {
            Console.Write($"DoublyLinkedList<{typeof(T).Name}> (Count={Count}) : ");
            if (IsEmpty) { Console.WriteLine("[vide]"); return; }

            Console.Write("null ⇄ ");
            var courant = _head;
            while (courant != null)
            {
                Console.Write(courant.Data);
                Console.Write(courant.Next != null ? " ⇄ " : " ⇄ null");
                courant = courant.Next;
            }
            Console.WriteLine();
        }
    }
}
