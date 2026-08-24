using System;
using System.Collections.Generic;

namespace RPG.Combate
{
    public enum TipoEfeito
    {
        Queimadura,      // dano fixo por turno
        Veneno,          // dano fixo por turno
        Atordoamento,    // pula o turno
        Regeneracao,     // cura por turno
        BuffDano,        // aumenta o dano causado
        DebuffDano        // reduz o dano causado
    }

    public class EfeitoStatus
    {
        public TipoEfeito Tipo { get; set; }
        public string Nome { get; set; }
        public int Duracao { get; set; }   // turnos restantes
        public int Valor { get; set; }     // dano/cura/percentual, depende do tipo

        public EfeitoStatus(TipoEfeito tipo, string nome, int duracao, int valor)
        {
            Tipo = tipo;
            Nome = nome;
            Duracao = duracao;
            Valor = valor;
        }

        // Aplica o efeito no início do turno do combatente afetado.
        // Retorna true se ele deve pular o turno (ex: atordoado).
        public bool AplicarNoTurno(ICombatente alvo)
        {
            switch (Tipo)
            {
                case TipoEfeito.Queimadura:
                case TipoEfeito.Veneno:
                    alvo.HP -= Valor;
                    if (alvo.HP < 0) alvo.HP = 0;
                    Console.WriteLine($"{alvo.Nome} sofre {Valor} de dano por {Nome}. HP: {alvo.HP}");
                    break;

                case TipoEfeito.Regeneracao:
                    alvo.HP += Valor;
                    Console.WriteLine($"{alvo.Nome} recupera {Valor} de HP por {Nome}.");
                    break;

                case TipoEfeito.Atordoamento:
                    Console.WriteLine($"{alvo.Nome} está atordoado e perde o turno!");
                    Duracao--;
                    return true;
            }

            Duracao--;
            return false;
        }
    }

    // Cria os efeitos padrão ligados a cada elemento
    public static class FabricaDeEfeitos
    {
        public static EfeitoStatus Queimadura(int danoPorTurno = 5, int duracao = 3)
            => new EfeitoStatus(TipoEfeito.Queimadura, "Queimadura", duracao, danoPorTurno);

        public static EfeitoStatus Veneno(int danoPorTurno = 4, int duracao = 4)
            => new EfeitoStatus(TipoEfeito.Veneno, "Veneno", duracao, danoPorTurno);

        public static EfeitoStatus Atordoamento(int duracao = 1)
            => new EfeitoStatus(TipoEfeito.Atordoamento, "Atordoamento", duracao, 0);

        public static EfeitoStatus Regeneracao(int curaPorTurno = 8, int duracao = 3)
            => new EfeitoStatus(TipoEfeito.Regeneracao, "Regeneração", duracao, curaPorTurno);
    }
}