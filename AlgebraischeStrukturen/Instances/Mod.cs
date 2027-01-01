using AlgebraischeStrukturen.Structures.DualOp;

namespace AlgebraischeStrukturen.Instances;

public readonly record struct Mod<TMod> : IKommutativerRingMitEins<Mod<TMod>>
    where TMod : IModulus
{
    public int Value { get; }

    public Mod(int value) => Value = Norm(value);

    private static int Norm(int x)
    {
        int m = TMod.Value;
        return ((x % m) + m) % m;
    }

    public static Mod<TMod> AdditiveIdentity => new(0);
    public static Mod<TMod> MultiplicativeIdentity => new(1);

    public static Mod<TMod> operator +(Mod<TMod> left, Mod<TMod> right)
        => new(left.Value + right.Value);

    public static Mod<TMod> operator -(Mod<TMod> value)
        => new(-value.Value);

    public static Mod<TMod> operator *(Mod<TMod> left, Mod<TMod> right)
        => new(left.Value * right.Value);

    
    public static Mod<TMod> Inverse(Mod<TMod> a)
    {
        int m = TMod.Value;
        int t = 0, newT = 1;
        int r = m, newR = a.Value;

        while (newR != 0)
        {
            int quotient = r / newR;
            (t, newT) = (newT, t - quotient * newT);
            (r, newR) = (newR, r - quotient * newR);
        }

        if (r > 1)
            throw new InvalidOperationException($"{a.Value} ist in Z_{m} keine Einheit (nicht teilerfremd zu {m}).");

        return new(t);
    }

    public override string ToString() => $"{Value} (mod {TMod.Value})";
}