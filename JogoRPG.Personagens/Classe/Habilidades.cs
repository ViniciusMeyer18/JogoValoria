using RPG.Elementos;

namespace RPG.Habilidades
{
    public class Habilidade
    {
        public string Nome { get; set; }
        public int Dano { get; set; }
        public Elemento Elemento { get; set; }

        public Habilidade(string nome, int dano, Elemento elemento)
        {
            Nome = nome;
            Dano = dano;
            Elemento = elemento;
        }
    }
}