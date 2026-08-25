namespace RPG.Missoes
{
    public class Missao
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public TipoObjetivo Objetivo { get; set; }
        public int QuantidadeAlvo { get; set; }
        public int Progresso { get; set; }
        public int RecompensaXp { get; set; }
        public int RecompensaOuro { get; set; }
        public string? NomeAlvo { get; set; }

        public Missao(
            string titulo,
            string descricao,
            TipoObjetivo objetivo,
            int quantidadeAlvo,
            int recompensaXp,
            int recompensaOuro,
            string? nomeAlvo = null)
        {
            Titulo = titulo;
            Descricao = descricao;
            Objetivo = objetivo;
            QuantidadeAlvo = quantidadeAlvo;
            Progresso = 0;
            RecompensaXp = recompensaXp;
            RecompensaOuro = recompensaOuro;
            NomeAlvo = nomeAlvo;
        }

        public bool EstaConcluida()
        {
            return Progresso >= QuantidadeAlvo;
        }

        public void RegistrarProgresso(int quantidade = 1)
        {
            if (EstaConcluida())
                return;

            Progresso += quantidade;

            if (Progresso > QuantidadeAlvo)
                Progresso = QuantidadeAlvo;
        }
    }
}