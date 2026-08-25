using RPG.Geradores;
using Valoria.Models;
using Valoria.Utils;

namespace Valoria.World;

public class RuinasAntigas
{
    public const string ChaveArea = "RuinasAntigas";
    public string Nome { get; } = "Ruínas Antigas";

    private const int ChanceChefe = 5; // % de chance do chefe aparecer num encontro

    public void Entrar(Jogador jogador)
    {
        if (!Areas.EstaDesbloqueada(ChaveArea, jogador.Nivel))
        {
            Console.Clear();
            int nivelNecessario = Areas.NivelNecessarioPara(ChaveArea);
            Console.WriteLine("As Ruínas Antigas estão seladas por uma magia antiga.");
            Console.WriteLine($"Você precisa ser nível {nivelNecessario} para entrar. (Nível atual: {jogador.Nivel})");
            Console.WriteLine();
            Console.WriteLine("Pressione ENTER para voltar...");
            Console.ReadLine();
            return;
        }

        Console.Clear();

        Console.WriteLine("""
                          ╔══════════════════════════════════════════╗
                          ║                                          ║
                          ║             RUÍNAS ANTIGAS               ║
                          ║                                          ║
                          ╚══════════════════════════════════════════╝
                          """);

        Console.WriteLine();
        Console.WriteLine("Pedras cobertas de musgo guardam segredos esquecidos.");
        Console.WriteLine("Um perigo maior espreita entre as colunas quebradas...");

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

        Console.WriteLine("Você avança pelas ruínas em silêncio...");
        Console.WriteLine();

        int chance = Randomizador.Numero(1, 100);

        if (chance <= Constantes.ChanceEncontroRuinas)
        {
            bool apareceuChefe = Randomizador.Numero(1, 100) <= ChanceChefe;
            var monstro = apareceuChefe
                ? GeradorMonstros.GerarChefePorArea(jogador.Nivel, ChaveArea)
                : GeradorMonstros.GerarPorArea(jogador.Nivel, ChaveArea);

            // Se por algum motivo não houver chefe cadastrado, cai pro monstro comum
            monstro ??= GeradorMonstros.GerarPorArea(jogador.Nivel, ChaveArea);

            if (apareceuChefe)
            {
                Console.WriteLine("⚠ Você sente uma presença poderosa se aproximando...");
            }
            else
            {
                Console.WriteLine("⚔ Algo se move nas sombras!");
            }

            Console.WriteLine("Pressione ENTER para continuar...");
            Console.ReadLine();

            Console.WriteLine($"{(apareceuChefe ? "O temível" : "Um")} {monstro.Nome} surge das ruínas!");
            Console.WriteLine("Pressione ENTER para continuar...");
            Console.ReadLine();

            var telaCombate = new Valoria.UI.TelaCombate();
            telaCombate.Executar(jogador, monstro);
        }
        else
        {
            Console.WriteLine("Você encontra apenas escombros e silêncio.");
            Console.WriteLine();
            Console.WriteLine("Pressione ENTER para continuar...");
            Console.ReadLine();
        }
    }
}