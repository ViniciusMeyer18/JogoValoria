using System.Collections.Generic;
using RPG.Combate;
using RPG.Elementos;
using RPG.Habilidades;
using RPG.Systems;

namespace RPG.Classes
{
    public abstract class Classe : ICombatente
    {
        public string Nome { get; set; }
        public int HP { get; set; }
        public int Dano { get; set; }
        public Elemento Elemento { get; set; }

        public List<Habilidade> Habilidades { get; set; }
        
        public List<EfeitoStatus> EfeitosAtivos { get; set; } = new();
        
        public Inventario Inventario { get; set; } = new Inventario();

        public Classe(
            string nome,
            int hp,
            int dano,
            Elemento elemento)
        
        {
            Nome = nome;
            HP = hp;
            Dano = dano;
            Elemento = elemento;

            Habilidades = new List<Habilidade>();
            

        }

        public virtual void MostrarStatus()
        {
            Console.WriteLine($"Classe: {Nome}");
            Console.WriteLine($"HP: {HP}");
            Console.WriteLine($"Dano: {Dano}");
            Console.WriteLine($"Elemento: {Elemento}");

            Console.WriteLine("\nHabilidades:");

            foreach (var habilidade in Habilidades)
            {
                Console.WriteLine(
                    $"- {habilidade.Nome} | " +
                    $"Dano: {habilidade.Dano} | " +
                    $"Elemento: {habilidade.Elemento}"
                );
            }
        }
    }
}