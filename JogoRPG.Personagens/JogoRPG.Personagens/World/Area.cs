namespace Valoria.World;

// Sistema central de desbloqueio de áreas por nível.
// Pra adicionar uma área nova no futuro, só acrescenta uma linha no dicionário.
public static class Areas
{
    public static readonly Dictionary<string, int> NivelMinimo = new()
    {
        { "FlorestaSombria", 1 },
        { "RuinasAntigas", 3 },
    };

    public static bool EstaDesbloqueada(string area, int nivelJogador)
    {
        if (!NivelMinimo.TryGetValue(area, out int nivelNecessario))
            return true; // área não cadastrada aqui = sempre liberada

        return nivelJogador >= nivelNecessario;
    }

    public static int NivelNecessarioPara(string area)
    {
        return NivelMinimo.TryGetValue(area, out int nivel) ? nivel : 1;
    }
}