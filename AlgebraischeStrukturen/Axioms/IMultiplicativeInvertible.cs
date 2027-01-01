namespace AlgebraischeStrukturen.Axioms;

public interface IMultiplicativeInvertible<TSelf>
    where TSelf : IMultiplicativeInvertible<TSelf>
{
    static abstract TSelf MultiplicativeInverse(TSelf value);
}