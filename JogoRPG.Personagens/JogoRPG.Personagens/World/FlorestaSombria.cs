using RPG.Geradores;
using Valoria.Models;
using Valoria.Utils;

namespace Valoria.World;

public class FlorestaSombria
{
    public string Nome { get; } = "Floresta Sombria";

    public void Entrar(Jogador jogador)
    {
        Console.Clear();

        Console.WriteLine("""
                          ╔══════════════════════════════════════════╗
                          ║                                          ║
                          ║             FLORESTA SOMBRIA             ║
                          ║                                          ║
                          ╚══════════════════════════════════════════╝
                          """);

        Console.WriteLine();
        Console.WriteLine("Árvores enormes bloqueiam a luz do sol.");
        Console.WriteLine("Você sente que está sendo observado...");

        bool explorando = true;

        while (explorando && jogador.Vida > 0)
        {
            Console.WriteLine();
            Console.WriteLine("[1] Explorar");
            Console.WriteLine("[2] Voltar para Valen");
            Console.WriteLine();
            Console.Write("Escolha: ");

            string escolha = Console.ReadLine() ?? "";

            switch (escolha)
            {
                case "1":
                    Explorar(jogador);
                    if (jogador.Vida <= 0)
                        explorando = false;
                    break;

                case "2":
                    explorando = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    private void Explorar(Jogador jogador)
    {
        Console.Clear();

        Console.WriteLine("Você continua explorando a floresta...");
        Console.WriteLine();

        int chance = Randomizador.Numero(1, 100);

        if (chance <= Constantes.ChanceEncontroFloresta)
        {
            bool apareceuChefeGlobal = Randomizador.Numero(1, 100) <= Constantes.ChanceChefeGlobal;
            var monstro = apareceuChefeGlobal
                ? GeradorMonstros.GerarChefeGlobal(jogador.Nivel)
                : GeradorMonstros.Gerar(jogador.Nivel);

            monstro ??= GeradorMonstros.Gerar(jogador.Nivel);

            if (apareceuChefeGlobal)
            {
                Console.WriteLine($"⚠ Um {monstro.Nome} lendário aparece no seu caminho!");
            }
            else
            {
                Console.WriteLine("⚔ Um inimigo apareceu!");
            }

            Pausar();

            if (!apareceuChefeGlobal)
            {
                Console.WriteLine($"Um {monstro.Nome} bloqueia seu caminho!");
                Pausar();
            }

            var telaCombate = new Valoria.UI.TelaCombate();
            telaCombate.Executar(jogador, monstro);
        }
        else
        {
            Console.WriteLine("Você encontrou um caminho vazio.");
            Console.WriteLine("O vento sopra entre as árvores...");
            Pausar();
        }
    }

    private static void Pausar()
    {
        Console.WriteLine();
        Console.WriteLine("Pressione ENTER para continuar...");
        Console.ReadLine();
    }
}