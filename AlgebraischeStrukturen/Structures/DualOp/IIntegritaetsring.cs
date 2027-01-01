using AlgebraischeStrukturen.Axioms;

namespace AlgebraischeStrukturen.Structures.DualOp;

public interface IIntegritaetsring<TSelf>
    : IKommutativerRingMitEins<TSelf>,
        INoZeroDivisors<TSelf>
    where TSelf : IIntegritaetsring<TSelf>;