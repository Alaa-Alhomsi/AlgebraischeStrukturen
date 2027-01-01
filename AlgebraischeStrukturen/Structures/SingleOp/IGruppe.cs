using AlgebraischeStrukturen.Axioms;

namespace AlgebraischeStrukturen.Structures.SingleOp;

public interface IGruppe<TSelf>
    : IMonoid<TSelf>,
        IInvertible<TSelf>
    where TSelf : IGruppe<TSelf>;