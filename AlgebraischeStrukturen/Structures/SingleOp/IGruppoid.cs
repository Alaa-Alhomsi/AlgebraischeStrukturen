namespace AlgebraischeStrukturen.Structures.SingleOp;

public interface IGruppoid<TSelf> where TSelf : IGruppoid<TSelf>
{
    static abstract TSelf Combine(TSelf left, TSelf right);
}