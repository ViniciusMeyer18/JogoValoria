using RPG.Classes;
using Valoria.Models;
using Valoria.Save;

namespace Valoria.UI;

public class MenuPrincipal
{
    public Jogador? Iniciar()
    {
        while (true)
        {
            ConsoleUI.Limpar();

            Console.ForegroundColor = ConsoleColor.DarkYellow;

            Console.WriteLine("""
            ╔══════════════════════════════════════════╗
            ║                                          ║
            ║          L E N D A S  D E               ║
            ║              V A L O R I A               ║
            ║                                          ║
            ║       O destino do reino está           ║
            ║              em suas mãos.               ║
            ║                                          ║
            ╚══════════════════════════════════════════╝
            """);

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("              [1] NOVO JOGO");
            Console.WriteLine("              [2] CONTINUAR");
            Console.WriteLine("              [3] CRÉDITOS");
            Console.WriteLine("              [4] SAIR");
            Console.WriteLine();

            int opcao = ConsoleUI.LerOpcao(1, 4);

            switch (opcao)
            {
                case 1:
                    return CriarPersonagem();

                case 2:
                    var jogadorCarregado = ContinuarJogo();
                    if (jogadorCarregado != null)
                        return jogadorCarregado;
                    break;

                case 3:
                    MostrarCreditos();
                    break;

                case 4:
                    ConsoleUI.Limpar();
                    Console.WriteLine("Obrigado por jogar Lendas de Valoria!");
                    return null;
            }
        }
    }

    private Jogador? ContinuarJogo()
    {
        ConsoleUI.Limpar();
        ConsoleUI.Titulo("CONTINUAR");

        if (!SistemaSave.ExisteSave())
        {
            Console.WriteLine("Nenhum save encontrado.");
            ConsoleUI.Pausar();
            return null;
        }

        // Cria um jogador temporário só pra receber os dados salvos
        var jogador = new Jogador("Temp", "Guerreiro");

        if (SistemaSave.Carregar(jogador))
        {
            Console.WriteLine($"\nBem-vindo de volta, {jogador.Nome}!");
            ConsoleUI.Pausar();
            return jogador;
        }

        Console.WriteLine("Não foi possível carregar o save.");
        ConsoleUI.Pausar();
        return null;
    }

    private Jogador CriarPersonagem()
    {
        ConsoleUI.Limpar();

        ConsoleUI.Titulo("CRIAÇÃO DE PERSONAGEM");

        Console.Write("Digite o nome do seu personagem: ");

        string nome = Console.ReadLine() ?? "Herói";

        while (string.IsNullOrWhiteSpace(nome))
        {
            Console.Write("Nome inválido. Digite novamente: ");
            nome = Console.ReadLine() ?? "";
        }

        ConsoleUI.Limpar();

        ConsoleUI.Titulo("ESCOLHA SUA CLASSE");

        Console.WriteLine("""
        [1] GUERREIRO

             Vida: 180
             Dano: 40
            Escudo: 50

            Especialidade:
            Redução de 15% do dano
        """);

        Console.WriteLine("""
        [2] MAGO

             Vida: 125
             Dano: 75
             Renascer: 7%

            Especialidade:
            Poderes elementais
        """);

        Console.WriteLine("""
        [3] ARQUEIRO

             Vida: 150
             Dano: 20-30
             Crítico: 50-75%

            Especialidade:
            Ataques críticos
        """);

        Console.WriteLine("""
        [4] PALADINO

             Vida: 130
             Dano: 30
             Poço da Vida: 100

            Especialidade:
            Cura por turno
        """);

        Console.WriteLine();

        int escolha = ConsoleUI.LerOpcao(1, 4);

        string classe = escolha switch
        {
            1 => "Guerreiro",
            2 => "Mago",
            3 => "Arqueiro",
            4 => "Paladino",
            _ => throw new Exception()
        };

        Jogador jogador = new Jogador(nome, classe);

        ConsoleUI.Limpar();

        ConsoleUI.Titulo("PERSONAGEM CRIADO!");

        jogador.MostrarStatus();

        ConsoleUI.Pausar();

        return jogador;
    }

    private void MostrarCreditos()
    {
        ConsoleUI.Limpar();

        ConsoleUI.Titulo("CRÉDITOS");

        Console.WriteLine("Lendas de Valoria");
        Console.WriteLine();
        Console.WriteLine("RPG medieval por turnos");
        Console.WriteLine("Desenvolvido em C#");
        Console.WriteLine();
        Console.WriteLine("Projeto acadêmico");

        ConsoleUI.Pausar();
    }
}