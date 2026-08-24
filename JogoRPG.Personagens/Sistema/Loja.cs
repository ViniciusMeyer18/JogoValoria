using System;
using System.Collections.Generic;
using RPG.Armas;
using RPG.Classes;
using Valoria.Item;

namespace RPG.Systems
{
    public class Loja
    {
        public List<Armas.Armas> Produtos { get; set; } = new List<Armas.Armas>();
        public List<Item> Pocoes { get; set; } = new List<Item>();

        public Loja()
        {
            Produtos.Add(new Espada());
            Produtos.Add(new Machado());
            Produtos.Add(new Arco());
            Produtos.Add(new Cajado());

            Pocoes.Add(new PocaoVida());
            Pocoes.Add(new PocaoMana());
            Pocoes.Add(new PocaoForca());
        }

        public void MostrarLoja()
        {
            Console.WriteLine("\n=== ARMAS ===");
            for (int i = 0; i < Produtos.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {Produtos[i].Nome} - Dano: {Produtos[i].DanoBase} | Preço: {Produtos[i].Preco} Ouro");
            }

            Console.WriteLine("\n=== POÇÕES ===");
            for (int i = 0; i < Pocoes.Count; i++)
            {
                Console.WriteLine($"[{Produtos.Count + i + 1}] {Pocoes[i].Nome} - {Pocoes[i].Descricao} | Preço: {Pocoes[i].Valor} Ouro");
            }
        }

        public void ComprarItem(int index, Classe jogador)
        {
            if (index > 0 && index <= Produtos.Count)
            {
                Armas.Armas armaComprada = Produtos[index - 1];
                jogador.Inventario.AdicionarArma(armaComprada);
                Console.WriteLine($"Você comprou a arma: {armaComprada.Nome}!");
            }
            else if (index > Produtos.Count && index <= Produtos.Count + Pocoes.Count)
            {
                int indicePocao = index - Produtos.Count - 1;
                Item pocaoComprada = Pocoes[indicePocao];
                jogador.Inventario.AdicionarPocao(pocaoComprada);
                Console.WriteLine($"Você comprou: {pocaoComprada.Nome}!");
            }
            else
            {
                Console.WriteLine("Opção inválida.");
            }
        }

        public int PrecoDoItem(int index)
        {
            if (index > 0 && index <= Produtos.Count)
                return Produtos[index - 1].Preco;

            if (index > Produtos.Count && index <= Produtos.Count + Pocoes.Count)
                return Pocoes[index - Produtos.Count - 1].Valor;

            return int.MaxValue; // índice inválido, nunca vai passar na checagem de ouro
        }

        public int TotalDeItens => Produtos.Count + Pocoes.Count;
    }
}