namespace SD4_Lib
{
    // ╔══════════════════════════════════════════════════════════════════╗
    // ║  Nœuds  —  Briques de base des listes chaînées                 ║
    // ║                                                                  ║
    // ║  Un nœud = une DONNÉE + un (ou deux) POINTEUR(S) vers voisin. ║
    // ║                                                                  ║
    // ║  Différence fondamentale avec tableau :                         ║
    // ║  • Tableau : cases contigus en mémoire, accès par index O(1).  ║
    // ║  • Chaînée : cases dispersées en mémoire, liées par références. ║
    // ║              Accès par index O(n) — on suit les liens.          ║
    // ║                                                                  ║
    // ║  Visualisation mémoire :                                        ║
    // ║  Tableau  : [A][B][C][D]  ← contigu                            ║
    // ║  Chaînée  : [A|→][B|→][C|→][D|∅]  ← dispersé, lié             ║
    // ╚══════════════════════════════════════════════════════════════════╝

    // ─────────────────────────────────────────────────────────────────────
    // Nœud pour liste SIMPLEMENT chaînée
    // Chaque nœud connaît uniquement son SUCCESSEUR.
    //
    //   ┌──────┬──────┐     ┌──────┬──────┐     ┌──────┬──────┐
    //   │ Data │ Next │────▶│ Data │ Next │────▶│ Data │ null │
    //   └──────┴──────┘     └──────┴──────┘     └──────┴──────┘
    // ─────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Nœud d'une liste simplement chaînée.
    /// Connaît sa donnée et le nœud suivant (Next).
    /// </summary>
    public class SinglyNode<T>
    {
        /// <summary>Donnée stockée dans ce nœud.</summary>
        public T Data { get; set; }

        /// <summary>
        /// Référence vers le nœud suivant.
        /// null si ce nœud est le dernier de la liste.
        /// </summary>
        public SinglyNode<T>? Next { get; set; }

        public SinglyNode(T data)
        {
            Data = data;
            Next = null; // Par défaut : nœud isolé
        }

        public override string ToString() => $"[{Data}]";
    }

    // ─────────────────────────────────────────────────────────────────────
    // Nœud pour liste DOUBLEMENT chaînée
    // Chaque nœud connaît son SUCCESSEUR et son PRÉDÉCESSEUR.
    //
    //        ┌──────┬──────┬──────┐     ┌──────┬──────┬──────┐
    //  null ◀│ Prev │ Data │ Next │────▶│ Prev │ Data │ Next │▶ null
    //        └──────┴──────┴──────┘  ◀──└──────┴──────┴──────┘
    //
    // Avantage : parcours dans LES DEUX SENS, suppression O(1) si on
    //            a déjà la référence du nœud.
    // Coût     : 1 référence supplémentaire par nœud (Prev).
    // ─────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Nœud d'une liste doublement chaînée.
    /// Connaît sa donnée, le nœud suivant (Next) et le nœud précédent (Prev).
    /// </summary>
    public class DoublyNode<T>
    {
        /// <summary>Donnée stockée.</summary>
        public T Data { get; set; }

        /// <summary>Référence vers le nœud suivant (null si dernier).</summary>
        public DoublyNode<T>? Next { get; set; }

        /// <summary>Référence vers le nœud précédent (null si premier).</summary>
        public DoublyNode<T>? Prev { get; set; }

        public DoublyNode(T data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }

        public override string ToString() => $"[{Data}]";
    }

    // ─────────────────────────────────────────────────────────────────────
    // Nœud pour liste CIRCULAIRE (simplement ou doublement chaînée)
    // Identique à SinglyNode, mais le dernier nœud pointe vers la TÊTE
    // au lieu de null.
    //
    //   ┌──────┬──────┐     ┌──────┬──────┐     ┌──────┬──────┐
    //   │ Data │ Next │────▶│ Data │ Next │────▶│ Data │ Next │─┐
    //   └──────┴──────┘  ┌──└──────┴──────┘     └──────┴──────┘ │
    //          ▲          │                                       │
    //          └──────────┘──────────────────────────────────────┘
    //
    // La "circularité" est une propriété de la LISTE, pas du nœud.
    // On réutilise la même classe SinglyNode, c'est le code de la liste
    // qui s'assure que le dernier.Next pointe sur la tête.
    // ─────────────────────────────────────────────────────────────────────
    // (pas de classe dédiée : on réutilise SinglyNode<T> pour la circulaire)
}
