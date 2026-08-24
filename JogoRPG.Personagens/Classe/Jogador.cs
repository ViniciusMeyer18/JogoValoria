using System;
using RPG.Classes;
using Valoria.Save;
using RPG.Missoes;

namespace Valoria.Models;

public class Jogador : Personagem
{
    // Informações do jogador
    public string Classe { get; set; }

    // Economia
    public int Ouro { get; private set; }

    // Instância real da classe escolhida — é ela quem luta de verdade
    public Classe PersonagemDeCombate { get; private set; }

    public Missao? MissaoAtual { get; set; }

    // Construtor
    public Jogador(string nome, string classe)
        : base(nome)
    {
        Classe = classe;
        Ouro = 100;
        PersonagemDeCombate = CriarClasse(classe, nome);

        // Sincroniza Vida/VidaMaxima com o HP inicial da classe escolhida
        RestaurarAtributosBase(1, 0, PersonagemDeCombate.HP, PersonagemDeCombate.HP, PersonagemDeCombate.Dano);
    }

    private static Classe CriarClasse(string nomeClasse, string nome)
    {
        Classe instancia = nomeClasse switch
        {
            "Guerreiro" => new Guerreiro(),
            "Mago" => new Mago(),
            "Arqueiro" => new Arqueiro(),
            "Paladino" => new Paladino(),
            _ => throw new ArgumentException($"Classe desconhecida: {nomeClasse}")
        };

        instancia.Nome = nome;
        return instancia;
    }

    // Copia HP/Dano da classe de combate pros atributos herdados de Personagem.
    // Chame depois de cada combate e antes de salvar.
    public void SincronizarComCombate()
    {
        RestaurarAtributosBase(Nivel, Experiencia, PersonagemDeCombate.HP, VidaMaxima, PersonagemDeCombate.Dano);
    }

    // Adiciona ouro
    // Adiciona ouro
    public void AdicionarOuro(int quantidade)
    {
        if (quantidade <= 0)
            return;

        Ouro += quantidade;

        if (MissaoAtual?.Objetivo == TipoObjetivo.ConseguirOuro)
        {
            MissaoAtual.RegistrarProgresso(quantidade);
        }
    }

    // Remove ouro
    public bool GastarOuro(int quantidade)
    {
        if (quantidade <= 0)
            return false;

        if (Ouro < quantidade)
            return false;

        Ouro -= quantidade;
        return true;
    }

    // Adiciona experiência
    public void AdicionarExperiencia(int quantidade)
    {
        if (quantidade <= 0)
            return;

        Experiencia += quantidade;
    }

    // Converte o estado atual do jogador em dados prontos pra salvar
    public DadosSalvamento ExportarDados()
    {
        SincronizarComCombate();

        return new DadosSalvamento
        {
            Nome = Nome,
            Classe = Classe,
            Nivel = Nivel,
            Experiencia = Experiencia,
            Vida = Vida,
            VidaMaxima = VidaMaxima,
            Dano = Dano,
            Ouro = Ouro
        };
    }

    // Restaura o estado do jogador a partir de dados carregados de um save
    public void CarregarDados(DadosSalvamento dados)
    {
        Nome = dados.Nome;
        Classe = dados.Classe;
        Ouro = dados.Ouro;
        PersonagemDeCombate = CriarClasse(dados.Classe, dados.Nome);
        PersonagemDeCombate.HP = dados.Vida;
        RestaurarAtributosBase(dados.Nivel, dados.Experiencia, dados.Vida, dados.VidaMaxima, dados.Dano);
    }

    // Mostra os dados do jogador
    public override void MostrarStatus()
    {
        Console.WriteLine("╔══════════════════════════════════╗");
        Console.WriteLine("║         STATUS DO JOGADOR        ║");
        Console.WriteLine("╚══════════════════════════════════╝");
        Console.WriteLine();

        Console.WriteLine($"Nome:        {Nome}");
        Console.WriteLine($"Classe:      {Classe}");
        Console.WriteLine($"Nível:       {Nivel}");
        Console.WriteLine($"Vida:        {Vida}/{VidaMaxima}");
        Console.WriteLine($"Dano:        {Dano}");
        Console.WriteLine($"Experiência: {Experiencia}");
        Console.WriteLine($"Ouro:        {Ouro}");
    }
}