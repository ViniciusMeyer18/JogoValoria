using RPG.Combate;
using RPG.Habilidades;
using RPG.Missoes;
using RPG.Monstros;
using Valoria.Models;
using Valoria.Utils;

namespace Valoria.UI;

public class TelaCombate
{
    public int MostrarMenu(Jogador jogador, string nomeInimigo, int vidaInimigo, int vidaMaximaInimigo)
    {
        ConsoleUI.Limpar();

        ConsoleUI.Titulo("COMBATE");

        Console.WriteLine($" INIMIGO: {nomeInimigo}");

        BarraVida.Mostrar(
            nomeInimigo,
            vidaInimigo,
            vidaMaximaInimigo);

        Console.WriteLine();

        ConsoleUI.Linha();

        Console.WriteLine();

        Console.WriteLine($" {jogador.Nome}");

        BarraVida.Mostrar(
            "Jogador",
            jogador.Vida,
            jogador.VidaMaxima);

        Console.WriteLine();

        Console.WriteLine("""
                          ╔══════════════════════════════════════╗
                          ║              AÇÕES                   ║
                          ╠══════════════════════════════════════╣
                          ║                                      ║
                          ║  [1]  Atacar                        ║
                          ║  [2]  Defender                     ║
                          ║  [3]  Habilidades                  ║
                          ║  [4]  Inventário                   ║
                          ║  [5]  Fugir                        ║
                          ║                                      ║
                          ╚══════════════════════════════════════╝
                          """);

        return ConsoleUI.LerOpcao(1, 5);
    }

    // Roda o combate inteiro por turnos usando o menu acima.
    // Retorna true se o jogador venceu, false se fugiu ou perdeu.
    public bool Executar(Jogador jogador, Monstro monstro)
    {
        bool combateAtivo = true;
        bool vitoria = false;

        while (combateAtivo)
        {
            bool jogadorDefendendo = false;

            int opcao = MostrarMenu(jogador, monstro.Nome, monstro.HP, monstro.HPMaximo);

            switch (opcao)
            {
                case 1: // Atacar
                    SistemaCombate.ExecutarAtaque(jogador.PersonagemDeCombate, monstro);
                    break;

                case 2: // Defender
                    jogadorDefendendo = true;
                    Console.WriteLine($"\n{jogador.Nome} se prepara para se defender!");
                    ConsoleUI.Pausar();
                    break;

                case 3: // Habilidades
                    var habilidade = EscolherHabilidade(jogador.PersonagemDeCombate);
                    if (habilidade != null)
                        SistemaCombate.ExecutarAtaque(jogador.PersonagemDeCombate, monstro, habilidade);
                    break;

                case 4: // Inventário
                    UsarItemEmCombate(jogador);
                    break;

                case 5: // Fugir
                    if (Randomizador.Chance(50))
                    {
                        Console.WriteLine("\nVocê fugiu do combate!");
                        ConsoleUI.Pausar();
                        return false;
                    }

                    Console.WriteLine("\nVocê tentou fugir, mas não conseguiu!");
                    ConsoleUI.Pausar();
                    break;
            }

            jogador.SincronizarComCombate();

            if (monstro.HP <= 0)
            {
                vitoria = true;
                combateAtivo = false;
                break;
            }

            // Turno do inimigo
            int danoInimigo = CalculadoraDano.Calcular(
                monstro,
                jogador.PersonagemDeCombate,
                monstro.Habilidades.Count > 0
                    ? monstro.Habilidades[0]
                    : new Habilidade("Ataque", monstro.Dano, monstro.Elemento));

            if (jogadorDefendendo)
                danoInimigo /= 2;

            Console.WriteLine($"\n{monstro.Nome} ataca {jogador.Nome}!");
            SistemaCombate.AplicarDano(jogador.PersonagemDeCombate, danoInimigo);
            jogador.SincronizarComCombate();

            if (jogador.PersonagemDeCombate.HP <= 0)
            {
                vitoria = false;
                combateAtivo = false;
                break;
            }

            ConsoleUI.Pausar();
        }

        if (vitoria)
        {
            Console.WriteLine();
            Console.WriteLine($" Você derrotou {monstro.Nome}!");

            int xp = 15 * jogador.Nivel;
            int ouro = 10 * jogador.Nivel;

            jogador.AdicionarExperiencia(xp);
            jogador.AdicionarOuro(ouro);
            Console.WriteLine($"Você ganhou {xp} XP e {ouro} de ouro.");

            if (jogador.MissaoAtual != null && jogador.MissaoAtual.Objetivo == TipoObjetivo.DerrotarMonstros)
            {
                jogador.MissaoAtual.RegistrarProgresso();
                Console.WriteLine($"Progresso da missão: {jogador.MissaoAtual.Progresso}/{jogador.MissaoAtual.QuantidadeAlvo}");
            }

            ConsoleUI.Pausar();
        }
        else if (jogador.PersonagemDeCombate.HP <= 0)
        {
            Console.WriteLine();
            Console.WriteLine("Você foi derrotado...");

            jogador.PersonagemDeCombate.HP = jogador.VidaMaxima / 2;
            jogador.SincronizarComCombate();

            ConsoleUI.Pausar();
        }

        return vitoria;
    }

    private Habilidade? EscolherHabilidade(RPG.Classes.Classe personagem)
    {
        if (personagem.Habilidades.Count == 0)
        {
            Console.WriteLine("\nVocê não tem habilidades disponíveis.");
            ConsoleUI.Pausar();
            return null;
        }

        Console.WriteLine("\n=== HABILIDADES ===");
        for (int i = 0; i < personagem.Habilidades.Count; i++)
        {
            var h = personagem.Habilidades[i];
            Console.WriteLine($"[{i + 1}] {h.Nome} - Dano: {h.Dano} ({h.Elemento})");
        }

        int escolha = ConsoleUI.LerOpcao(1, personagem.Habilidades.Count);
        return personagem.Habilidades[escolha - 1];
    }

    private void UsarItemEmCombate(Jogador jogador)
    {
        var pocoes = jogador.PersonagemDeCombate.Inventario.Pocoes;

        if (pocoes.Count == 0)
        {
            Console.WriteLine("\nVocê não tem poções.");
            ConsoleUI.Pausar();
            return;
        }

        Console.WriteLine("\n=== POÇÕES ===");
        for (int i = 0; i < pocoes.Count; i++)
            Console.WriteLine($"[{i + 1}] {pocoes[i].Nome}");

        int escolha = ConsoleUI.LerOpcao(1, pocoes.Count);

        var pocao = pocoes[escolha - 1];
        pocao.Usar(jogador);
        pocoes.RemoveAt(escolha - 1);

        ConsoleUI.Pausar();
    }
}