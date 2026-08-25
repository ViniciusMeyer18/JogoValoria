// Systems/RepositorioMonstros.cs
using System.Text.Json;

namespace RPG.Systems
{
    public static class RepositorioMonstros
    {
        private static List<MonstroData>? _cache;

        public static List<MonstroData> ObterTodos()
        {
            if (_cache != null)
                return _cache;

            string caminho = Path.Combine(AppContext.BaseDirectory, "Monstro", "monstro.json");

            if (!File.Exists(caminho))
                throw new FileNotFoundException($"Arquivo de monstros não encontrado em: {caminho}");

            string json = File.ReadAllText(caminho);
            var arquivo = JsonSerializer.Deserialize<MonstroArquivo>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            _cache = arquivo?.Monstros ?? new List<MonstroData>();
            return _cache;
        }

        public static List<MonstroData> ObterPorArea(string area)
        {
            return ObterTodos()
                .Where(m => !m.EhChefe && (string.IsNullOrEmpty(m.Area) || m.Area == area))
                .ToList();
        }

        public static MonstroData? ObterChefe(string area)
        {
            return ObterTodos().FirstOrDefault(m => m.EhChefe && m.Area == area);
        }

        public static List<MonstroData> ObterChefesGlobais()
        {
            return ObterTodos().Where(m => m.EhChefe && string.IsNullOrEmpty(m.Area)).ToList();
        }
    }
}