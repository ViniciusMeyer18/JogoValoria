using RPG.Classes;
using Valoria.Models;

namespace Valoria.UI;

public class TelaStatus
{
    public void Mostrar(Jogador jogador)
    {
        ConsoleUI.Limpar();

        ConsoleUI.Titulo("STATUS DO PERSONAGEM");

        Console.ForegroundColor = ConsoleColor.Yellow;

        Console.WriteLine($"Nome: {jogador.Nome}");
        Console.WriteLine($"Classe: {jogador.Classe}");
        Console.WriteLine($"Nível: {jogador.Nivel}");
        Console.WriteLine();

        Console.ResetColor();

        Console.WriteLine($" Vida: {jogador.Vida}/{jogador.VidaMaxima}");
        Console.WriteLine($" Dano: {jogador.Dano}");
        Console.WriteLine($" XP: {jogador.Experiencia}");
        Console.WriteLine($" Ouro: {jogador.Ouro}");

        Console.WriteLine();

        MostrarInformacoesEspecificas(jogador);

        ConsoleUI.Pausar();
    }

    private void MostrarInformacoesEspecificas(Jogador jogador)
    {
        switch (jogador.PersonagemDeCombate)
        {
            case Guerreiro guerreiro:
                Console.WriteLine($" Escudo: {guerreiro.Escudo}");
                break;

            case Mago mago:
                Console.WriteLine($" Elemento: {mago.Elemento}");
                break;

            case Arqueiro arqueiro:
                Console.WriteLine($" Dano: {arqueiro.DanoMinimo}-{arqueiro.DanoMaximo}");
                break; 

            case Paladino paladino:
                Console.WriteLine($" Poço da Vida: {paladino.PocoDaVida}");
                break; 
        }
    }
}