using AlgebraischeStrukturen.Instances;
using AlgebraischeStrukturen.Structures.DualOp;

// Z_6: Kommutativer Ring mit Eins, aber Nullteiler!
var a = new Mod<M6>(2);
var b = new Mod<M6>(3);
Console.WriteLine($"2 * 3 in Z_6 = {a * b}"); // 0 (mod 6)

// Z_5: Echter Körper!
var x = new PrimeMod<M5>(3);
var inv = PrimeMod<M5>.MultiplicativeInverse(x);
Console.WriteLine($"3^-1 in Z_5 = {inv}");       // 2 (mod 5)
Console.WriteLine($"3 * 3^-1 in Z_5 = {x * inv}"); // 1 (mod 5)

// Eine generische Methode, die NUR für Körper kompiliert:
static T Solve<T>(T factor, T result) where T : IKoerper<T>
    => T.MultiplicativeInverse(factor) * result;

Console.WriteLine($"3 * x = 4 in Z_5 => x = {Solve(x, new PrimeMod<M5>(4))}"); // 3 (mod 5)