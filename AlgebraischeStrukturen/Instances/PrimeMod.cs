using AlgebraischeStrukturen.Structures.DualOp;

namespace AlgebraischeStrukturen.Instances;

public readonly record struct PrimeMod<TPrime> : IKoerper<PrimeMod<TPrime>>
    where TPrime : IModulus
{
    public int Value { get; }

    static PrimeMod()
    {
        int p = TPrime.Value;
        if (!IsPrime(p))
            throw new ArgumentException($"{p} ist keine Primzahl – Z_{p} ist kein Körper.");
    }

    public PrimeMod(int value) => Value = Norm(value);

    private static int Norm(int x)
    {
        int p = TPrime.Value;
        return ((x % p) + p) % p;
    }

    private static bool IsPrime(int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;
        for (int i = 3; i * i <= n; i += 2)
            if (n % i == 0) return false;
        return true;
    }

    public static PrimeMod<TPrime> AdditiveIdentity => new(0);
    public static PrimeMod<TPrime> MultiplicativeIdentity => new(1);

    public static PrimeMod<TPrime> operator +(PrimeMod<TPrime> left, PrimeMod<TPrime> right)
        => new(left.Value + right.Value);

    public static PrimeMod<TPrime> operator -(PrimeMod<TPrime> value)
        => new(-value.Value);

    public static PrimeMod<TPrime> operator *(PrimeMod<TPrime> left, PrimeMod<TPrime> right)
        => new(left.Value * right.Value);

    public static PrimeMod<TPrime> MultiplicativeInverse(PrimeMod<TPrime> value)
    {
        if (value.Value == 0)
            throw new DivideByZeroException("0 hat kein multiplikatives Inverses.");
        
        var inv = Mod<TPrime>.Inverse(new Mod<TPrime>(value.Value));
        return new(inv.Value);
    }

    public override string ToString() => $"{Value} (mod {TPrime.Value})";
}