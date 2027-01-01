using AlgebraischeStrukturen.Axioms;

namespace AlgebraischeStrukturen.Structures.DualOp;

public interface IKommutativerRing<TSelf>
    : IRing<TSelf>,
        ICommutative<TSelf> 
    where TSelf : IKommutativerRing<TSelf>;