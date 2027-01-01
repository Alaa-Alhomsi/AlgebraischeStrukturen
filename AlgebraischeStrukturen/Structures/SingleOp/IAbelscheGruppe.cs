using AlgebraischeStrukturen.Axioms;

namespace AlgebraischeStrukturen.Structures.SingleOp;

public interface IAbelscheGruppe<TSelf>
    : IGruppe<TSelf>,
        ICommutative<TSelf>
    where TSelf : IAbelscheGruppe<TSelf>;