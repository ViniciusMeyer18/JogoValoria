using Valoria.Models;

namespace Valoria.Item;

public abstract class Item
{
    public string Nome { get; protected set; }
    public string Descricao { get; protected set; }
    public int Valor { get; protected set; }

    protected Item(string nome, string descricao, int valor)
    {
        Nome = nome;
        Descricao = descricao;
        Valor = valor;
    }

    public virtual void Mostrar()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Descrição: {Descricao}");
        Console.WriteLine($"Valor: {Valor} ouro");
    }

    // Cada item decide o que acontece quando é usado.
    // Por padrão, avisa que não pode ser usado (ex: armas).
    public virtual void Usar(Jogador jogador)
    {
        Console.WriteLine($"{Nome} não pode ser usado diretamente.");
    }
}