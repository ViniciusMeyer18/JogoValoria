using System;
using System.Collections.Generic;

namespace JogoRPG.Sistemas
{
    // Instância única de Random compartilhada pelo projeto.
    // Evita o bug clássico de "new Random()" em vários lugares
    // pegar a mesma seed quando criados quase ao mesmo tempo.
    public static class Sorteio
    {
        private static readonly Random rng = new();

        public static int Inteiro(int minInclusivo, int maxExclusivo) => rng.Next(minInclusivo, maxExclusivo);

        public static double Chance() => rng.NextDouble();

        public static T Escolher<T>(IList<T> lista) => lista[rng.Next(lista.Count)];

        // Escolhe um item considerando pesos (ex: 75% normal, 20% elite, 5% chefe)
        public static T EscolherPonderado<T>(IList<(T item, int peso)> itensComPeso)
        {
            int pesoTotal = 0;
            foreach (var (_, peso) in itensComPeso) pesoTotal += peso;

            int sorteado = rng.Next(pesoTotal);
            int acumulado = 0;

            foreach (var (item, peso) in itensComPeso)
            {
                acumulado += peso;
                if (sorteado < acumulado) return item;
            }

            return itensComPeso[^1].item; // fallback de segurança
        }
    }
}