namespace Valoria;

public abstract class Personagem
{
    // Informações básicas
    public string Nome { get; set; }

    // Atributos
    public int Vida { get; protected set; }
    public int VidaMaxima { get; protected set; }
    public int Dano { get; protected set; }

    // Nível e experiência
    public int Nivel { get; protected set; }
    public int Experiencia { get; protected set; }

    // Construtor
    protected Personagem(string nome)
    {
        Nome = nome;
        Nivel = 1;
        Experiencia = 0;
    }
    
    // Permite que uma classe derivada restaure os atributos base
// (usado ao carregar um jogo salvo, já que os setters acima são protegidos)
    protected void RestaurarAtributosBase(int nivel, int experiencia, int vida, int vidaMaxima, int dano)
    {
        Nivel = nivel;
        Experiencia = experiencia;
        Vida = vida;
        VidaMaxima = vidaMaxima;
        Dano = dano;
    }

    // Verifica se o personagem está vivo
    public bool EstaVivo()
    {
        return Vida > 0;
    }

    // Recebe dano
    public virtual void ReceberDano(int dano)
    {
        Vida -= dano;

        if (Vida < 0)
        {
            Vida = 0;
        }
    }

    // Cura o personagem
    public virtual void Curar(int quantidade)
    {
        Vida += quantidade;

        if (Vida > VidaMaxima)
        {
            Vida = VidaMaxima;
        }
    }

    // Mostra informações básicas
    public virtual void MostrarStatus()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Nível: {Nivel}");
        Console.WriteLine($"Vida: {Vida}/{VidaMaxima}");
        Console.WriteLine($"Dano: {Dano}");
        Console.WriteLine($"Experiência: {Experiencia}");
    }
}