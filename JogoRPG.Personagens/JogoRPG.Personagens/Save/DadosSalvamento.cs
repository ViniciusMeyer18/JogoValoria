namespace Valoria.Save
{
    // Representa exatamente o que vai pro JSON — sem lógica, só dados
    public class DadosSalvamento
    {
        public string Nome { get; set; } = "";
        public string Classe { get; set; } = "";
        public int Nivel { get; set; }
        public int Experiencia { get; set; }
        public int Vida { get; set; }
        public int VidaMaxima { get; set; }
        public int Dano { get; set; }
        public int Ouro { get; set; }
    }
}