namespace AlgebraischeStrukturen.Axioms;

public interface IHasIdentity<TSelf> where TSelf : IHasIdentity<TSelf>
{
    static abstract TSelf Identity { get; }
}