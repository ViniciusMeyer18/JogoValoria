using System;
using System.Collections.Generic;
using RPG.Elementos;
using RPG.Habilidades;

namespace RPG.Combate
{
    // Contrato comum entre Classe (personagens jogáveis) e Monstro
    public interface ICombatente
    {
        string Nome { get; set; }
        int HP { get; set; }
        int Dano { get; set; }
        Elemento Elemento { get; set; }
        List<Habilidade> Habilidades { get; set; }
        List<EfeitoStatus> EfeitosAtivos { get; set; }
    }

    public static class SistemaCombate
    {
        public static void AplicarDano(ICombatente alvo, int dano)
        {
            alvo.HP -= dano;
            if (alvo.HP < 0) alvo.HP = 0;
            Console.WriteLine($"{alvo.Nome} recebeu {dano} de dano. HP: {alvo.HP}");
        }

        public static bool EstaVivo(ICombatente c) => c.HP > 0;

        public static void ExecutarAtaque(ICombatente atacante, ICombatente defensor, Habilidade? habilidade = null)
        {
            var habilidadeUsada = habilidade ?? (atacante.Habilidades.Count > 0
                ? atacante.Habilidades[0]
                : new Habilidade("Ataque Básico", atacante.Dano, atacante.Elemento));

            int dano = CalculadoraDano.Calcular(atacante, defensor, habilidadeUsada);

            Console.WriteLine($"{atacante.Nome} usa {habilidadeUsada.Nome} em {defensor.Nome}!");
            AplicarDano(defensor, dano);

            if (EstaVivo(defensor))
                CalculadoraDano.TentarAplicarEfeitoElemental(defensor, habilidadeUsada.Elemento);
        }

        // Processa os efeitos de status no início do turno. Retorna true se deve pular o turno.
        public static bool ProcessarEfeitos(ICombatente combatente)
        {
            bool pulaTurno = false;

            for (int i = combatente.EfeitosAtivos.Count - 1; i >= 0; i--)
            {
                var efeito = combatente.EfeitosAtivos[i];
                if (efeito.AplicarNoTurno(combatente))
                    pulaTurno = true;

                if (efeito.Duracao <= 0)
                    combatente.EfeitosAtivos.RemoveAt(i);
            }

            return pulaTurno;
        }

        public static ICombatente ExecutarBatalha(ICombatente jogador, ICombatente inimigo)
        {
            var turnos = new GerenciadorTurnos(new[] { jogador, inimigo });

            while (EstaVivo(jogador) && EstaVivo(inimigo))
            {
                var atual = turnos.CombatenteAtual;
                var alvo = atual == jogador ? inimigo : jogador;

                Console.WriteLine($"\n--- Turno {turnos.NumeroDoTurno}: {atual.Nome} ---");

                bool pula = ProcessarEfeitos(atual);

                if (!EstaVivo(atual)) { turnos.Avancar(); continue; }

                if (!pula)
                    ExecutarAtaque(atual, alvo);

                if (!EstaVivo(alvo))
                {
                    Console.WriteLine($"{alvo.Nome} foi derrotado!");
                    break;
                }

                turnos.Avancar();
            }

            return EstaVivo(jogador) ? jogador : inimigo;
        }
    }
}