using RPG.Combate;
using RPG.Elementos;
using RPG.Habilidades;
using RPG.Systems;

namespace RPG.Monstros
{
    public class Monstro : ICombatente
    {
        public string Nome { get; set; }

        public int HPMaximo { get; set; }
        public int HP { get; set; }

        public int Dano { get; set; }
        public int Defesa { get; set; }

        public Elemento Elemento { get; set; }

        public List<Habilidade> Habilidades { get; set; }

        public List<EfeitoStatus> EfeitosAtivos { get; set; } = new();

        public Inventario Inventario { get; set; } = new Inventario();

        public int XpConcedido { get; set; }
        public int OuroConcedido { get; set; }
        public string Descricao { get; set; }

        public Monstro(
            string nome,
            int hp,
            int dano,
            int defesa,
            Elemento elemento,
            List<Habilidade> habilidades,
            int xpConcedido,
            int ouroConcedido,
            string descricao)
        {
            Nome = nome;

            HPMaximo = hp;
            HP = hp;

            Dano = dano;
            Defesa = defesa;

            Elemento = elemento;

            Habilidades = habilidades;

            XpConcedido = xpConcedido;
            OuroConcedido = ouroConcedido;
            Descricao = descricao;
        }
    }
}