using RPG.Systems;
using Valoria.Models;

namespace Valoria.UI;

public class TelaLoja
{
    public void Mostrar(Jogador jogador)
    {
        var loja = new Loja();
        bool executando = true;

        while (executando)
        {
            ConsoleUI.Limpar();
            ConsoleUI.Titulo("LOJA DE VALEN");

            Console.WriteLine($"Seu ouro: {jogador.Ouro}");

            loja.MostrarLoja();

            Console.WriteLine();
            Console.WriteLine($"[{loja.TotalDeItens + 1}] Sair da loja");
            Console.WriteLine();

            int opcao = ConsoleUI.LerOpcao(1, loja.TotalDeItens + 1);

            if (opcao == loja.TotalDeItens + 1)
            {
                executando = false;
                continue;
            }

            int preco = loja.PrecoDoItem(opcao);

            if (jogador.GastarOuro(preco))
            {
                loja.ComprarItem(opcao, jogador.PersonagemDeCombate);
            }
            else
            {
                Console.WriteLine("Ouro insuficiente!");
            }

            ConsoleUI.Pausar();
        }
    }
}