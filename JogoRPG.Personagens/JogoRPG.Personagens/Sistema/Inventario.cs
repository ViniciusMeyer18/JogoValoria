using System;
using System.Collections.Generic;
using RPG.Armas;
using Valoria.Item;

namespace RPG.Systems
{
    public class Inventario
    {
        public List<Armas.Armas> Armas { get; private set; } = new List<Armas.Armas>();
        public int CapacidadeMaxima { get; set; } = 20;

        public List<Item> Pocoes { get; private set; } = new List<Item>();

        public bool AdicionarArma(Armas.Armas arma)
        {
            if (Armas.Count >= CapacidadeMaxima)
            {
                Console.WriteLine("Inventário cheio!");
                return false;
            }

            Armas.Add(arma);
            Console.WriteLine($"{arma.Nome} foi adicionado ao inventário.");
            return true;
        }

        public void ListarItens()
        {
            Console.WriteLine("=== INVENTÁRIO ===");
            if (Armas.Count == 0)
            {
                Console.WriteLine("O inventário está vazio.");
                return;
            }

            for (int i = 0; i < Armas.Count; i++)
            {
                Console.WriteLine($"[{i + 1}]. {Armas[i].Nome} (Dano: {Armas[i].DanoBase} | Preço: {Armas[i].Preco}g)");
            }
        }

        public bool AdicionarPocao(Item pocao)
        {
            Pocoes.Add(pocao);
            Console.WriteLine($"{pocao.Nome} foi adicionada ao inventário.");
            return true;
        }

        public void ListarPocoes()
        {
            Console.WriteLine("\n=== POÇÕES ===");

            if (Pocoes.Count == 0)
            {
                Console.WriteLine("Nenhuma poção no inventário.");
                return;
            }

            for (int i = 0; i < Pocoes.Count; i++)
                Console.WriteLine($"[{i + 1}] {Pocoes[i].Nome} - {Pocoes[i].Descricao}");
        }
    }
}