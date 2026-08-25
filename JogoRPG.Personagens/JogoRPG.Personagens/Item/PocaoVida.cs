using Valoria.Models;
using Valoria.Utils;

namespace Valoria.Item;

public class PocaoVida : Item
{
    public int Cura { get; private set; }

    public PocaoVida() : base(
        nome: "Poção de Vida",
        descricao: "Recupera pontos de vida.",
        valor: 30)
    {
        Cura = Constantes.CuraPocaoVida;
    }

    public override void Usar(Jogador jogador)
    {
        int vidaAntes = jogador.Vida;

        jogador.Curar(Cura);

        int vidaCurada = jogador.Vida - vidaAntes;

        Console.WriteLine();
        Console.WriteLine($"{jogador.Nome} usou uma Poção de Vida!");
        Console.WriteLine($"+{vidaCurada} HP");
    }
}