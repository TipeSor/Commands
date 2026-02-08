// Yoinked not mine
public static class FastMath
{
    // Lanczos approximation for Gamma function
    public static double Gamma(double z)
    {
        double[] p = [
            676.5203681218851,
            -1259.1392167224028,
            771.32342877765313,
            -176.61502916214059,
            12.507343278686905,
            -0.13857109526572012,
            9.9843695780195716e-6,
            1.5056327351493116e-7
        ];

        if (z < 0.5)
            return Math.PI / (Math.Sin(Math.PI * z) * Gamma(1 - z));

        z -= 1;
        double x = 0.99999999999980993;

        for (int i = 0; i < p.Length; i++)
            x += p[i] / (z + i + 1);

        double t = z + p.Length - 0.5;
        return Math.Sqrt(2 * Math.PI) * Math.Pow(t, z + 0.5) * Math.Exp(-t) * x;
    }

    // Factorial using Gamma
    public static double Factorial(double n)
    {
        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(n), "n must be >= 0");

        return Gamma(n + 1);
    }
}
