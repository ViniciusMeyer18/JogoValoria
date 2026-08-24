using Valoria.Models;

namespace Valoria.UI;

public static class ConsoleUI
{
    public static void Limpar()
    {
        Console.Clear();
    }

    public static void Pausar()
    {
        Console.WriteLine();
        Console.WriteLine("Pressione ENTER para continuar...");
        Console.ReadLine();
    }

    public static void Titulo(string titulo)
    {
        Console.WriteLine("╔══════════════════════════════════════════╗");
        Console.WriteLine($"║ {titulo.PadRight(40)} ║");
        Console.WriteLine("╚══════════════════════════════════════════╝");
        Console.WriteLine();
    }

    public static void Linha()
    {
        Console.WriteLine("════════════════════════════════════════════");
    }

    public static void MostrarJogador(Jogador jogador)
    {
        Console.WriteLine($" {jogador.Nome}");
        Console.WriteLine($"Classe: {jogador.Classe}");
        Console.WriteLine($" Vida: {jogador.Vida}/{jogador.VidaMaxima}");
        Console.WriteLine($" Ouro: {jogador.Ouro}");
        Console.WriteLine($" Nível: {jogador.Nivel}");
    }

    public static int LerOpcao(int minimo, int maximo)
    {
        while (true)
        {
            Console.Write("Escolha: ");

            string entrada = Console.ReadLine() ?? "";

            if (int.TryParse(entrada, out int opcao))
            {
                if (opcao >= minimo && opcao <= maximo)
                {
                    return opcao;
                }
            }

            Console.WriteLine(
                $"Digite uma opção entre {minimo} e {maximo}.");
        }
    }
}