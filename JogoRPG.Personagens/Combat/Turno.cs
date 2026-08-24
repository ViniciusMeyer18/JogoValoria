using System.Collections.Generic;

namespace RPG.Combate
{
    // Controla a ordem/ciclo dos turnos entre os combatentes de uma batalha
    public class GerenciadorTurnos
    {
        private readonly List<ICombatente> ordem;
        private int indiceAtual;

        public int NumeroDoTurno { get; private set; } = 1;

        public GerenciadorTurnos(IEnumerable<ICombatente> combatentes)
        {
            ordem = new List<ICombatente>(combatentes);
            indiceAtual = 0;
        }

        public ICombatente CombatenteAtual => ordem[indiceAtual];

        // Avança para o próximo combatente vivo
        public void Avancar()
        {
            do
            {
                indiceAtual = (indiceAtual + 1) % ordem.Count;
                if (indiceAtual == 0) NumeroDoTurno++;
            }
            while (ordem[indiceAtual].HP <= 0 && AlguemVivo());
        }

        public bool AlguemVivo()
        {
            foreach (var c in ordem)
                if (c.HP > 0) return true;

            return false;
        }
    }
}