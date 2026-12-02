namespace AdventUtils;

public class MathUtils
{
    public static int Mod(int value, int mod) => (Math.Abs(value * mod) + value) % mod;
}