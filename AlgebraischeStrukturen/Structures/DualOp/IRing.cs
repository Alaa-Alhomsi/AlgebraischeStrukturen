using System.Numerics;
using AlgebraischeStrukturen.Axioms;

namespace AlgebraischeStrukturen.Structures.DualOp;

public interface IRing<TSelf>
    : IAdditionOperators<TSelf, TSelf, TSelf>,
        IUnaryNegationOperators<TSelf, TSelf>,
        IAdditiveIdentity<TSelf, TSelf>,
        IMultiplyOperators<TSelf, TSelf, TSelf>,
        IDistributive<TSelf>
    where TSelf : IRing<TSelf>;