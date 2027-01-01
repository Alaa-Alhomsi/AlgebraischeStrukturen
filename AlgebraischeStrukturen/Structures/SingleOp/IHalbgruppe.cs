using AlgebraischeStrukturen.Axioms;

namespace AlgebraischeStrukturen.Structures.SingleOp;

public interface IHalbgruppe<TSelf>
    : IGruppoid<TSelf>,
        IAssociative<TSelf>
    where TSelf : IHalbgruppe<TSelf>;