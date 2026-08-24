using System;
using RPG.Classes;

namespace RPG.Systems
{
    public class SistemaXP
    {
        public int XpAtual { get; private set; } = 0;
        private SistemaNivel _sistemaNivel;

        public SistemaXP(SistemaNivel sistemaNivel)
        {
            _sistemaNivel = sistemaNivel;
        }

        public void GanharXP(int quantidade, Classe jogador)
        {
            XpAtual += quantidade;
            Console.WriteLine($"Você ganhou {quantidade} de XP! ({XpAtual}/{_sistemaNivel.XpParaProximoNivel})");

            // Caso o XP ganho passe do limite, ele sobe de nível (pode subir mais de um se ganhar muita XP)
            while (XpAtual >= _sistemaNivel.XpParaProximoNivel)
            {
                XpAtual -= _sistemaNivel.XpParaProximoNivel;
                _sistemaNivel.SubirDeNivel(jogador);
            }
        }
    }
}