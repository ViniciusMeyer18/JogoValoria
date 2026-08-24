namespace Valoria.Utils;

public static class SonsConsole
{
    public static void Sucesso()
    {
        Console.Beep(800, 100);
        Console.Beep(1000, 150);
    }

    public static void Erro()
    {
        Console.Beep(300, 200);
    }

    public static void Ataque()
    {
        Console.Beep(500, 100);
    }

    public static void Vitoria()
    {
        Console.Beep(600, 100);
        Console.Beep(800, 100);
        Console.Beep(1000, 200);
    }
}