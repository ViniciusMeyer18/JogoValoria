using System;
using RPG.Classes; // <-- Importando o namespace correto da sua Classe.cs

namespace RPG.Systems
{
    public class SistemaNivel
    {
        public int NivelAtual { get; private set; } = 1;
        public int XpParaProximoNivel { get; private set; } = 100;

        // Agora recebemos 'Classe' em vez de 'Jogador'
        public void SubirDeNivel(Classe personagem)
        {
            NivelAtual++;
            XpParaProximoNivel = NivelAtual * 100; // Curva de dificuldade
            
            // Aumenta os status do personagem
            // (Assumindo que na sua Classe.cs as propriedades se chamam Hp e Dano)
            personagem.HP += 20;
            personagem.Dano += 5;

            Console.WriteLine($"\n🎉 PARABÉNS! {personagem.Nome} subiu para o Nível {NivelAtual}! 🎉");
            Console.WriteLine($"Novos Status -> HP: {personagem.HP} | Dano: {personagem.Dano}\n");
        }
    }
}