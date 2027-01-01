namespace AlgebraischeStrukturen.Structures.DualOp;

public interface IKommutativerRingMitEins<TSelf> 
    : IKommutativerRing<TSelf>, 
        IRingMitEins<TSelf>
    where TSelf : IKommutativerRingMitEins<TSelf>;