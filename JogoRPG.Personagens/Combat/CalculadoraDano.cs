using RPG.Elementos;
using RPG.Habilidades;
using Valoria.Utils;

namespace RPG.Combate
{
    public static class CalculadoraDano
    {
        private const int ChanceEfeitoElemental = 25; // % de chance de aplicar status

        public static int Calcular(ICombatente atacante, ICombatente defensor, Habilidade habilidade)
        {
            int dano = habilidade.Dano;

            double multiplicadorElemental = CirculoElemental.MultiplicadorDano(
                habilidade.Elemento, defensor.Elemento);

            dano = (int)(dano * multiplicadorElemental);

            // Aplica buffs/debuffs de dano ativos no atacante
            foreach (var efeito in atacante.EfeitosAtivos)
            {
                if (efeito.Tipo == TipoEfeito.BuffDano)
                    dano = (int)(dano * (1 + efeito.Valor / 100.0));
                else if (efeito.Tipo == TipoEfeito.DebuffDano)
                    dano = (int)(dano * (1 - efeito.Valor / 100.0));
            }

            return dano < 0 ? 0 : dano;
        }

        // Tenta aplicar um efeito de status baseado no elemento da habilidade usada
        public static void TentarAplicarEfeitoElemental(ICombatente defensor, Elemento elemento)
        {
            if (!Randomizador.Chance(ChanceEfeitoElemental)) return;

            EfeitoStatus? efeito = elemento switch
            {
                Elemento.Fogo => FabricaDeEfeitos.Queimadura(),
                Elemento.Trevas => FabricaDeEfeitos.Veneno(),
                Elemento.Gelo => FabricaDeEfeitos.Atordoamento(),
                _ => null
            };

            if (efeito == null) return;

            defensor.EfeitosAtivos.Add(efeito);
            System.Console.WriteLine($"{defensor.Nome} foi afetado por {efeito.Nome}!");
        }
    }
}