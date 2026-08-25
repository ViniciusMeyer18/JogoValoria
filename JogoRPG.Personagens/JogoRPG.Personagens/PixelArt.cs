namespace Valoria.UI;

public static class PixelArt
{
    // Mapa de símbolos pra cores. Quer uma cor nova? Adiciona uma linha aqui.
    private static readonly Dictionary<char, ConsoleColor> Paleta = new()
    {
        ['.'] = ConsoleColor.DarkBlue,     // céu/fundo escuro
        ['#'] = ConsoleColor.DarkGray,     // pedra
        ['@'] = ConsoleColor.DarkGreen,    // musgo/folhas
        ['^'] = ConsoleColor.Black,        // sombra/entrada escura
        ['*'] = ConsoleColor.Yellow,       // brilho/detalhe
        ['~'] = ConsoleColor.DarkCyan,     // névoa/água
        ['O'] = ConsoleColor.Red,          // fogo/perigo
        ['+'] = ConsoleColor.White,        // destaque claro
        ['T'] = ConsoleColor.DarkYellow,   // tronco de árvore (ruínas)
        ['M'] = ConsoleColor.DarkMagenta,  // tronco roxo/sombrio (floresta)
        ['R'] = ConsoleColor.DarkRed,      // caminho avermelhado
    };

    public static void Desenhar(string[] linhas)
    {
        foreach (var linha in linhas)
        {
            foreach (char c in linha)
            {
                if (Paleta.TryGetValue(c, out var cor))
                {
                    Console.ForegroundColor = cor;
                    Console.Write("██");
                }
                else
                {
                    Console.Write("  ");
                }
            }
            Console.WriteLine();
        }
        Console.ResetColor();
    }

    public static void RuinasAntigas()
    {
        string[] arte = new string[]
        {
            ".....................................",
            "T....................................T",
            "T..T............................T...T",
            "T..T....@@@@........@@@@........T...T",
            "T..T...@####@......@####@.......T...T",
            "T..T...@#..#@......@#..#@.......T...T",
            "T..T...@#..#@..@@@@@#..#@.......T...T",
            "T..T...@#^^#@.@####@#^^#@.......T...T",
            "T..T...@#^^#@.@#..#@#^^#@.......T...T",
            "@@..@@@@#^^#@@@#..#@#^^#@@@@..@@....",
            "@@@@@@@@@^^^@@@@^^^^@@^^^@@@@@@@@...",
            "^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^"
        };

        Desenhar(arte);
    }

    public static void FlorestaSombria()
    {
        string[] arte = new string[]
        {
            "..........................",
            "M....M....M....M....M....M",
            "M....M....M....M....M....M",
            "M..@.M..@.M..@.M..@.M..@.M",
            "M..@.M..@.M..@.M..@.M..@.M",
            "M....M....M....M....M....M",
            "M....M....M....M....M....M",
            "RRRRRRRRRRRRRRRRRRRRRRRRRRR"
        };

        Desenhar(arte);
    }

    public static void CidadeDeValen()
    {
        string[] arte = new string[]
        {
            "..........................",
            "....####........####.....",
            "....#..#........#..#.....",
            "....#OO#........#OO#.....",
            "....####........####.....",
            "^^^^^^^^^^^^^^^^^^^^^^^^^^"
        };

        Desenhar(arte);
    }
}