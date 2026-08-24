using Valoria.Models;
using Valoria.Utils;

namespace Valoria.Item;

public class PocaoMana : Item
{
    public int Recuperacao { get; private set; }

    public PocaoMana() : base(
        nome: "Poção de Mana",
        descricao: "Recupera pontos de mana.",
        valor: 35)
    {
        Recuperacao = Constantes.RecuperacaoPocaoMana;
    }

    public void MostrarEfeito()
    {
        Console.WriteLine($"Recupera {Recuperacao} pontos de Mana.");
    }

    public override void Usar(Jogador jogador)
    {
        Console.WriteLine();
        Console.WriteLine($"{jogador.Nome} usou uma Poção de Mana!");
        MostrarEfeito();
        // Ainda não há sistema de mana no jogador — efeito só informativo por enquanto.
    }
}