using System.Numerics;

namespace AlgebraischeStrukturen.Structures.DualOp;

public interface IRingMitEins<TSelf>
    : IRing<TSelf>,
        IMultiplicativeIdentity<TSelf, TSelf>
    where TSelf : IRingMitEins<TSelf>;