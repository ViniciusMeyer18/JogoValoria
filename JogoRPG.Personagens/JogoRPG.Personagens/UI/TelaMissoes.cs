using RPG.Geradores;
using RPG.Missoes;
using Valoria.Models;

namespace Valoria.UI;

public class TelaMissoes
{
    public void Mostrar(Jogador jogador)
    {
        ConsoleUI.Limpar();
        ConsoleUI.Titulo("MISSÕES");

        if (jogador.MissaoAtual == null)
        {
            Console.WriteLine("Você não tem nenhuma missão ativa.");
            Console.WriteLine();
            Console.WriteLine("[1] Pegar uma nova missão");
            Console.WriteLine("[2] Voltar");
            Console.WriteLine();

            int opcao = ConsoleUI.LerOpcao(1, 2);

            if (opcao == 1)
            {
                jogador.MissaoAtual = GeradorMissoes.Gerar(jogador.Nivel);

                Console.WriteLine();
                Console.WriteLine($"Nova missão aceita: {jogador.MissaoAtual.Titulo}");
                Console.WriteLine(jogador.MissaoAtual.Descricao);
                Console.WriteLine($"Recompensa: {jogador.MissaoAtual.RecompensaXp} XP, {jogador.MissaoAtual.RecompensaOuro} Ouro");
                ConsoleUI.Pausar();
            }

            return;
        }

        var missao = jogador.MissaoAtual;

        Console.WriteLine($"Missão: {missao.Titulo}");
        Console.WriteLine(missao.Descricao);
        Console.WriteLine();
        Console.WriteLine($"Progresso: {missao.Progresso}/{missao.QuantidadeAlvo}");
        Console.WriteLine($"Recompensa: {missao.RecompensaXp} XP, {missao.RecompensaOuro} Ouro");

        if (missao.EstaConcluida())
        {
            Console.WriteLine();
            Console.WriteLine(" Missão concluída! Entregando recompensas...");

            jogador.AdicionarExperiencia(missao.RecompensaXp);
            jogador.AdicionarOuro(missao.RecompensaOuro);
            jogador.MissaoAtual = null;
        }

        ConsoleUI.Pausar();
    }
}