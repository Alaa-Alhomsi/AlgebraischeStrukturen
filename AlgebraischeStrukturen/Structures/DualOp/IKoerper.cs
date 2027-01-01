using AlgebraischeStrukturen.Axioms;

namespace AlgebraischeStrukturen.Structures.DualOp;

public interface IKoerper<TSelf>
    : IIntegritaetsring<TSelf>,
        IMultiplicativeInvertible<TSelf>
    where TSelf : IKoerper<TSelf>;