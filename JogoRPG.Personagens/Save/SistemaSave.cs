using System;
using System.IO;
using System.Text.Json;
using Valoria.Models;

namespace Valoria.Save
{
    public static class SistemaSave
    {
        private const string PastaSave = "Save";
        private const string NomeArquivo = "save.json";

        private static string CaminhoCompleto => Path.Combine(PastaSave, NomeArquivo);

        public static void Salvar(Jogador jogador)
        {
            Directory.CreateDirectory(PastaSave);

            var dados = jogador.ExportarDados();

            var opcoes = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(dados, opcoes);

            File.WriteAllText(CaminhoCompleto, json);
            Console.WriteLine("Jogo salvo com sucesso!");
        }

        public static bool ExisteSave()
        {
            return File.Exists(CaminhoCompleto);
        }

        // Carrega os dados salvos dentro de um Jogador já existente
        public static bool Carregar(Jogador jogador)
        {
            if (!ExisteSave())
            {
                Console.WriteLine("Nenhum save encontrado.");
                return false;
            }

            string json = File.ReadAllText(CaminhoCompleto);
            var dados = JsonSerializer.Deserialize<DadosSalvamento>(json);

            if (dados == null)
            {
                Console.WriteLine("Save corrompido ou inválido.");
                return false;
            }

            jogador.CarregarDados(dados);
            Console.WriteLine("Jogo carregado com sucesso!");
            return true;
        }
    }
}