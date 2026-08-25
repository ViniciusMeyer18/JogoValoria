namespace Valoria.Utils;

public static class Randomizador
{
    private static readonly Random random = new();

    public static int Numero(int minimo, int maximo)
    {
        return random.Next(minimo, maximo + 1);
    }

    public static bool Chance(int porcentagem)
    {
        return Numero(1, 100) <= porcentagem;
    }
}