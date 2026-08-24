namespace Valoria.Utils;

public static class BarraVida
{
    public static void Mostrar(
        string nome,
        int atual,
        int maximo,
        int tamanho = 20)
    {
        if (maximo <= 0)
            return;

        atual = Math.Clamp(atual, 0, maximo);

        double porcentagem = (double)atual / maximo;

        int preenchido = (int)(porcentagem * tamanho);
        int vazio = tamanho - preenchido;

        string barra =
            new string('█', preenchido) +
            new string('░', vazio);

        Console.WriteLine(
            $"{nome} HP: [{barra}] {atual}/{maximo}");
    }
}