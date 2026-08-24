using RPG.Geradores;
using Valoria.Models;
using Valoria.Utils;

namespace Valoria.World;

public class FlorestaSombria
{
    public string Nome { get; } = "Floresta Sombria";

    // Frases de entrada na floresta
    private static readonly SelecionadorSemRepeticao<string> DescricoesEntrada = new(new[]
    {
        "Árvores enormes bloqueiam a luz do sol.\nVocê sente que está sendo observado...",
        "O vento sopra entre os galhos secos, trazendo um cheiro estranho.",
        "Um silêncio pesado toma conta da floresta.",
        "Você ouve passos ao longe, mas ninguém aparece.",
        "As folhas rangem sob seus pés enquanto a névoa se espalha."
    });

    // Frases de exploração sem encontro
    private static readonly SelecionadorSemRepeticao<string> DescricoesExploracaoVazia = new(new[]
    {
        "Você encontrou um caminho vazio.\nO vento sopra entre as árvores...",
        "Nada além de galhos secos e silêncio.",
        "O caminho segue tranquilo, por enquanto.",
        "Você para por um instante, mas não há nada por perto.",
        "Apenas o farfalhar das folhas quebra o silêncio."
    });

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
        Console.WriteLine(DescricoesEntrada.Proximo());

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
            Console.WriteLine(" Um inimigo apareceu!");
            Pausar();

            var monstro = GeradorMonstros.Gerar(jogador.Nivel);
            Console.WriteLine($"Um {monstro.Nome} bloqueia seu caminho!");
            Pausar();

            var telaCombate = new Valoria.UI.TelaCombate();
            telaCombate.Executar(jogador, monstro);
        }
        else
        {
            Console.WriteLine(DescricoesExploracaoVazia.Proximo());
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