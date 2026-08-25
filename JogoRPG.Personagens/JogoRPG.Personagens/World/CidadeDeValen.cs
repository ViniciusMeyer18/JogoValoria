using Valoria.Utils;
using Valoria.Models;

namespace Valoria.World;

public class CidadeDeValen
{
    public string Nome { get; } = "Cidade de Valen";

    // Frases de entrada na cidade (usa {0} para o nome do jogador)
    private static readonly SelecionadorSemRepeticao<string> DescricoesEntrada = new(new[]
    {
        "Bem-vindo a Valen, {0}.",
        "As portas de Valen se abrem para você, {0}.",
        "Valen recebe mais um viajante: {0}.",
        "Você pisa novamente nas ruas de Valen, {0}.",
        "A cidade de Valen te aguarda, {0}."
    });

    // Frases ao explorar a cidade
    private static readonly SelecionadorSemRepeticao<string> DescricoesExplorar = new(new[]
    {
        "Você caminha pelas ruas de Valen.\n\nMercadores negociam suas mercadorias,\nguerreiros treinam na praça e viajantes\nchegam de terras distantes.\n\nA cidade parece tranquila...",
        "O sino da torre central badala ao longe.\n\nGuardas patrulham as muralhas em silêncio,\nenquanto o cheiro de pão fresco\nvem da padaria da praça.",
        "Crianças correm entre as barracas do mercado.\n\nUm menestrel toca uma melodia calma na praça,\ne estandartes coloridos balançam com a brisa.",
        "As ruas de Valen fervilham de movimento.\n\nComerciantes gritam preços, ferreiros martelam\nmetal em suas forjas, e o dia segue seu curso normal.",
        "Você passa pela praça central.\n\nAlguns moradores cochicham sobre rumores\nde criaturas nas terras próximas..."
    });

    public void Entrar(Jogador jogador)
    {
        Console.Clear();

        Console.WriteLine("""
        ╔══════════════════════════════════════════╗
        ║                                          ║
        ║             CIDADE DE VALEN              ║
        ║                                          ║
        ╚══════════════════════════════════════════╝
        """);

        Console.WriteLine();
        Console.WriteLine(string.Format(DescricoesEntrada.Proximo(), jogador.Nome));
        Console.WriteLine();

        Console.WriteLine("O que deseja fazer?");
        Console.WriteLine();
        Console.WriteLine("[1] Explorar a cidade");
        Console.WriteLine("[2] Ver status");
        Console.WriteLine("[3] Visitar a floresta");
        Console.WriteLine("[4] Sair");

        Console.WriteLine();
        Console.Write("Escolha: ");

        string escolha = Console.ReadLine() ?? "";

        switch (escolha)
        {
            case "1":
                ExplorarCidade();
                break;

            case "2":
                Console.Clear();
                jogador.MostrarStatus();
                Pausar();
                break;

            case "3":
                FlorestaSombria floresta = new();
                floresta.Entrar(jogador);
                break;

            case "4":
                return;

            default:
                Console.WriteLine("Opção inválida.");
                Pausar();
                break;
        }
    }

    private void ExplorarCidade()
    {
        Console.Clear();

        Console.WriteLine(DescricoesExplorar.Proximo());

        Pausar();
    }

    private static void Pausar()
    {
        Console.WriteLine();
        Console.WriteLine("Pressione ENTER para continuar...");
        Console.ReadLine();
    }
}