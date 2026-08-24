using RPG.Geradores;
using Valoria.Models;
using Valoria.Save;
using Valoria.Utils;
using Valoria.World;

namespace Valoria.UI;

public class MenuCidade
{
    // Frases quando nada acontece ao explorar
    private static readonly SelecionadorSemRepeticao<string> DescricoesExploracaoVazia = new(new[]
    {
        "Você caminha pelas ruas da cidade.\n\nMercadores vendem suas mercadorias.\nFerreiros trabalham em suas oficinas.\nA praça está cheia de aventureiros.",
        "O sino da torre central badala ao longe.\n\nGuardas patrulham as muralhas em silêncio,\nenquanto o cheiro de pão fresco\nvem da padaria da praça.",
        "Crianças correm entre as barracas do mercado.\n\nUm menestrel toca uma melodia calma na praça,\ne estandartes coloridos balançam com a brisa.",
        "As ruas de Valen fervilham de movimento.\n\nComerciantes gritam preços, ferreiros martelam\nmetal em suas forjas, e o dia segue seu curso normal.",
        "Você passa pela praça central.\n\nAlguns moradores cochicham sobre rumores\nde criaturas nas terras próximas..."
    });

    // Frases para quando um monstro aparece
    private static readonly SelecionadorSemRepeticao<string> DescricoesEncontro = new(new[]
    {
        " Um encontro inesperado nas ruas de Valen!",
        " Gritos ecoam por uma viela próxima!",
        " Algo se aproxima nas sombras da cidade!",
        " Os moradores correm assustados — um perigo se aproxima!",
        " Um alarme soa entre as construções de Valen!"
    });

    public void Abrir(Jogador jogador)
    {
        bool executando = true;

        while (executando)
        {
            ConsoleUI.Limpar();

            ConsoleUI.Titulo("CIDADE DE VALEN");

            ConsoleUI.MostrarJogador(jogador);

            Console.WriteLine();
            ConsoleUI.Linha();

            Console.WriteLine();
            Console.WriteLine("[1] Explorar cidade");
            Console.WriteLine("[2] Explorar Floresta Sombria");
            Console.WriteLine("[3] Inventário");
            Console.WriteLine("[4] Status");
            Console.WriteLine("[5] Loja");
            Console.WriteLine("[6] Missões");
            Console.WriteLine("[7] Salvar");
            Console.WriteLine("[8] Voltar ao menu");

            Console.WriteLine();

            int opcao = ConsoleUI.LerOpcao(1, 8);

            switch (opcao)
            {
                case 1:
                    ExplorarCidade(jogador);
                    break;

                case 2:
                    FlorestaSombria floresta = new();
                    floresta.Entrar(jogador);
                    break;

                case 3:
                    TelaInventario inventario = new();
                    inventario.Mostrar(jogador);
                    break;

                case 4:
                    TelaStatus status = new();
                    status.Mostrar(jogador);
                    break;

                case 5:
                    TelaLoja loja = new();
                    loja.Mostrar(jogador);
                    break;

                case 6:
                    TelaMissoes missoes = new();
                    missoes.Mostrar(jogador);
                    break;

                case 7:
                    ConsoleUI.Limpar();
                    ConsoleUI.Titulo("SALVAMENTO");

                    SistemaSave.Salvar(jogador);

                    ConsoleUI.Pausar();
                    break;

                case 8:
                    executando = false;
                    break;
            }
        }
    }

    private void ExplorarCidade(Jogador jogador)
    {
        ConsoleUI.Limpar();
        ConsoleUI.Titulo("EXPLORANDO VALEN");

        int chance = Randomizador.Numero(1, 100);

        if (chance <= Constantes.ChanceEncontroCidade)
        {
            Console.WriteLine(DescricoesEncontro.Proximo());
            ConsoleUI.Pausar();

            var monstro = GeradorMonstros.Gerar(jogador.Nivel);
            Console.WriteLine($"Um {monstro.Nome} apareceu!");
            ConsoleUI.Pausar();

            var telaCombate = new TelaCombate();
            telaCombate.Executar(jogador, monstro);
        }
        else
        {
            Console.WriteLine(DescricoesExploracaoVazia.Proximo());
            ConsoleUI.Pausar();
        }
    }
}