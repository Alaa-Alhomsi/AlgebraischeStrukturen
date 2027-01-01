namespace AlgebraischeStrukturen.Axioms;

public interface IInvertible<TSelf> where TSelf : IInvertible<TSelf>
{
    static abstract TSelf Invert(TSelf value);
}