// Systems/MonstroData.cs
namespace RPG.Systems
{
    public class MonstroData
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public int HpMaximo { get; set; }
        public int DanoBase { get; set; }
        public int Defesa { get; set; }
        public string Elemento { get; set; } = "";
        public int XpConcedido { get; set; }
        public int OuroConcedido { get; set; }
        public string Descricao { get; set; } = "";
    }

    public class MonstroArquivo
    {
        public List<MonstroData> Monstros { get; set; } = new();
    }
}