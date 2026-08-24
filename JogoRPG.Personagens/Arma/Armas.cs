using System;
using RPG.Elementos;

namespace RPG.Armas
{
    public abstract class Armas
    {
        public string Nome { get; set; }
        public int DanoBase { get; set; }
        public Elemento Elemento { get; set; }
        public string Descricao { get; set; }
        public int Preco { get; set; }

        public Armas(string nome, int danoBase, Elemento elemento, string descricao, int preco)
        {
            Nome = nome;
            DanoBase = danoBase;
            Elemento = elemento;
            Descricao = descricao;
            Preco = preco;
        }

        // Método virtual para permitir habilidades/efeitos passivos especiais de cada arma
        public virtual int CalcularDanoTotal(int danoUsuario)
        {
            return danoUsuario + DanoBase;
        }
    }
}