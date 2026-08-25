using Valoria.Models;
using Valoria.Utils;

namespace Valoria.Item;

public class PocaoForca : Item
{
    public int BonusDano { get; private set; }

    public PocaoForca() : base(
        nome: "Poção de Força",
        descricao: "Aumenta temporariamente o dano.",
        valor: 50)
    {
        BonusDano = Constantes.BonusPocaoForca;
    }

    public void MostrarEfeito()
    {
        Console.WriteLine($"Aumenta o dano em {BonusDano} pontos.");
    }

    public override void Usar(Jogador jogador)
    {
        jogador.PersonagemDeCombate.Dano += BonusDano;

        Console.WriteLine();
        Console.WriteLine($"{jogador.Nome} usou uma Poção de Força!");
        MostrarEfeito();
        Console.WriteLine($"Dano atual: {jogador.PersonagemDeCombate.Dano}");
    }
}