using System;
using System.Collections.Generic;
using System.Linq;
using RPG.Elementos;
using RPG.Habilidades;
using RPG.Monstros;
using RPG.Systems;
using Valoria.Utils;

namespace RPG.Geradores
{
    public static class GeradorMonstros
    {
        public static Monstro Gerar(int nivel, bool chefe = false)
        {
            var pool = RepositorioMonstros.ObterTodos().Where(m => !m.EhChefe).ToList();
            return GerarDoPool(pool, nivel, chefe);
        }

        public static Monstro GerarPorArea(int nivel, string area)
        {
            var pool = RepositorioMonstros.ObterPorArea(area);
            return GerarDoPool(pool, nivel, chefe: false);
        }

        public static Monstro? GerarChefePorArea(int nivel, string area)
        {
            var template = RepositorioMonstros.ObterChefe(area);
            if (template == null)
                return null;

            double escalaHP = 1 + (nivel - 1) * 0.12;
            double escalaDano = 1 + (nivel - 1) * 0.08;

            int hpFinal = (int)Math.Round(template.HpMaximo * escalaHP);
            int danoFinal = (int)Math.Round(template.DanoBase * escalaDano);

            Elemento elemento = Enum.Parse<Elemento>(template.Elemento, ignoreCase: true);
            var habilidades = GerarHabilidades(elemento, danoFinal, chefe: true);

            return new Monstro(
                template.Nome,
                hpFinal,
                danoFinal,
                template.Defesa,
                elemento,
                habilidades,
                template.XpConcedido,
                template.OuroConcedido,
                template.Descricao
            );
        }

        // Tenta gerar um chefe global (ex: Dragão). Retorna null se não houver nenhum cadastrado.
        public static Monstro? GerarChefeGlobal(int nivel)
        {
            var chefes = RepositorioMonstros.ObterChefesGlobais();
            if (chefes.Count == 0)
                return null;

            var template = chefes[Randomizador.Numero(0, chefes.Count - 1)];

            double escalaHP = 1 + (nivel - 1) * 0.12;
            double escalaDano = 1 + (nivel - 1) * 0.08;

            int hpFinal = (int)Math.Round(template.HpMaximo * escalaHP);
            int danoFinal = (int)Math.Round(template.DanoBase * escalaDano);

            Elemento elemento = Enum.Parse<Elemento>(template.Elemento, ignoreCase: true);
            var habilidades = GerarHabilidades(elemento, danoFinal, chefe: true);

            return new Monstro(
                template.Nome,
                hpFinal,
                danoFinal,
                template.Defesa,
                elemento,
                habilidades,
                template.XpConcedido,
                template.OuroConcedido,
                template.Descricao
            );
        }

        public static List<Monstro> GerarGrupo(int nivel, int quantidade)
        {
            var grupo = new List<Monstro>();

            for (int i = 0; i < quantidade; i++)
                grupo.Add(Gerar(nivel));

            return grupo;
        }

        private static Monstro GerarDoPool(List<MonstroData> pool, int nivel, bool chefe)
        {
            var template = pool[Randomizador.Numero(0, pool.Count - 1)];

            double multiplicadorHP = chefe ? 5.0 : 1.0;
            double multiplicadorDano = chefe ? 2.5 : 1.0;

            double escalaHP = 1 + (nivel - 1) * 0.12;
            double escalaDano = 1 + (nivel - 1) * 0.08;

            int hpFinal = (int)Math.Round(template.HpMaximo * multiplicadorHP * escalaHP);
            int danoFinal = (int)Math.Round(template.DanoBase * multiplicadorDano * escalaDano);
            int defesaFinal = template.Defesa;

            string nomeFinal = chefe ? $"Chefe {template.Nome}" : template.Nome;

            Elemento elemento = Enum.Parse<Elemento>(template.Elemento, ignoreCase: true);

            var habilidades = GerarHabilidades(elemento, danoFinal, chefe);

            return new Monstro(
                nomeFinal,
                hpFinal,
                danoFinal,
                defesaFinal,
                elemento,
                habilidades,
                template.XpConcedido,
                template.OuroConcedido,
                template.Descricao
            );
        }

        private static List<Habilidade> GerarHabilidades(Elemento elemento, int danoBase, bool chefe)
        {
            int quantidade = chefe ? 3 : Randomizador.Numero(1, 2);
            var habilidades = new List<Habilidade>();

            for (int i = 0; i < quantidade; i++)
            {
                string nome = NomePorElemento(elemento, i);
                int dano = (int)Math.Round(danoBase * 0.6);
                habilidades.Add(new Habilidade(nome, dano, elemento));
            }

            return habilidades;
        }

        private static string NomePorElemento(Elemento elemento, int indice)
        {
            string[] nomes = elemento switch
            {
                Elemento.Fogo => new[] { "Rajada de Fogo", "Explosão Ígnea", "Chamas Ardentes" },
                Elemento.Gelo => new[] { "Lâmina de Gelo", "Congelamento", "Nevasca" },
                Elemento.Raio => new[] { "Choque Elétrico", "Descarga", "Fúria dos Raios" },
                Elemento.Agua => new[] { "Jato d'Água", "Maré Cortante", "Redemoinho" },
                Elemento.Terra => new[] { "Investida de Pedra", "Terremoto", "Golpe Rochoso" },
                Elemento.Vento => new[] { "Corte de Vento", "Rajada Cortante", "Vendaval" },
                Elemento.Luz => new[] { "Fulgor Sagrado", "Julgamento Divino", "Luz Purificadora" },
                Elemento.Trevas => new[] { "Toque Sombrio", "Maldição", "Abraço das Trevas" },
                _ => new[] { "Ataque Especial" }
            };

            return nomes[indice % nomes.Length];
        }
    }
}