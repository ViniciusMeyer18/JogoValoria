using System.Collections.Generic;
using RPG.Missoes;
using Valoria.Utils;

namespace RPG.Geradores
{
    public static class GeradorMissoes
    {
        // Ajuste para os nomes reais dos seus inimigos (pasta Monstro/)
        private static readonly string[] InimigosDisponiveis =
        {
            "Goblin", "Orc", "Esqueleto", "Zumbi"
        };

        public static Missao Gerar(int nivel)
        {
            int sorteio = Randomizador.Numero(1, 2);

            return sorteio switch
            {
                1 => GerarCacaEspecifica(nivel),
                _ => GerarConseguirOuro(nivel)
                // 3 => GerarCacaChefe(nivel), // reativar quando o Boss existir no World
            };
        }

        private static Missao GerarCacaEspecifica(int nivel)
        {
            int quantidade = Randomizador.Numero(3, 7);
            string alvo = InimigosDisponiveis[Randomizador.Numero(0, InimigosDisponiveis.Length - 1)];

            return new Missao(
                "Caçada Direcionada",
                $"Derrote {quantidade} {alvo}(s).",
                TipoObjetivo.MatarInimigoEspecifico,
                quantidade,
                recompensaXp: 20 * nivel * quantidade / 3,
                recompensaOuro: 10 * nivel * quantidade / 3,
                nomeAlvo: alvo
            );
        }

        private static Missao GerarConseguirOuro(int nivel)
        {
            int quantidadeOuro = Randomizador.Numero(50, 50 * nivel);

            return new Missao(
                "Enchendo os Bolsos",
                $"Consiga {quantidadeOuro} de ouro.",
                TipoObjetivo.ConseguirOuro,
                quantidadeOuro,
                recompensaXp: 5 * nivel * quantidadeOuro / 10,
                recompensaOuro: 0
            );
        }

        private static Missao GerarCacaChefe(int nivel)
        {
            return new Missao(
                "Ameaça Maior",
                "Derrote o chefe que está aterrorizando a área.",
                TipoObjetivo.DerrotarChefe,
                1,
                recompensaXp: 150 * nivel,
                recompensaOuro: 80 * nivel
            );
        }
    }
}