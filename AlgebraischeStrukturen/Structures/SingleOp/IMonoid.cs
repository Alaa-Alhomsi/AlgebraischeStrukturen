using AlgebraischeStrukturen.Axioms;

namespace AlgebraischeStrukturen.Structures.SingleOp;

public interface IMonoid<TSelf>
    : IHalbgruppe<TSelf>,
        IHasIdentity<TSelf>
    where TSelf : IMonoid<TSelf>;