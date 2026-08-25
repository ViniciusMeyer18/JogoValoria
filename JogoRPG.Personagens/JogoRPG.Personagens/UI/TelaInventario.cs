using Valoria.Models;

namespace Valoria.UI;

public class TelaInventario
{
    public void Mostrar(Jogador jogador)
    {
        var inventario = jogador.PersonagemDeCombate.Inventario;
        bool executando = true;

        while (executando)
        {
            ConsoleUI.Limpar();
            ConsoleUI.Titulo("INVENTÁRIO");

            Console.WriteLine($"Jogador: {jogador.Nome}");
            Console.WriteLine();

            inventario.ListarItens();
            inventario.ListarPocoes();

            Console.WriteLine();
            Console.WriteLine("[1] Usar uma poção");
            Console.WriteLine("[2] Voltar");
            Console.WriteLine();

            int opcao = ConsoleUI.LerOpcao(1, 2);

            if (opcao == 2)
            {
                executando = false;
                continue;
            }

            if (inventario.Pocoes.Count == 0)
            {
                Console.WriteLine("Você não tem poções.");
                ConsoleUI.Pausar();
                continue;
            }

            Console.Write("\nQual poção usar (número)? ");
            if (int.TryParse(Console.ReadLine(), out int indice) &&
                indice >= 1 && indice <= inventario.Pocoes.Count)
            {
                var pocao = inventario.Pocoes[indice - 1];
                pocao.Usar(jogador);
                inventario.Pocoes.RemoveAt(indice - 1);
            }
            else
            {
                Console.WriteLine("Opção inválida.");
            }

            ConsoleUI.Pausar();
        }
    }
}