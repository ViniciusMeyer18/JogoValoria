namespace RPG.Elementos
{
    public static class CirculoElemental
    {
        public static double MultiplicadorDano(
            Elemento atacante,
            Elemento defensor)
        {
            if (atacante == defensor)
                return 1.0;

            // Fogo > Gelo
            if (atacante == Elemento.Fogo &&
                defensor == Elemento.Gelo)
                return 1.5;

            // Gelo > Raio
            if (atacante == Elemento.Gelo &&
                defensor == Elemento.Raio)
                return 1.5;

            // Raio > Água
            if (atacante == Elemento.Raio &&
                defensor == Elemento.Agua)
                return 1.5;

            // Água > Terra
            if (atacante == Elemento.Agua &&
                defensor == Elemento.Terra)
                return 1.5;

            // Terra > Vento
            if (atacante == Elemento.Terra &&
                defensor == Elemento.Vento)
                return 1.5;

            // Vento > Fogo
            if (atacante == Elemento.Vento &&
                defensor == Elemento.Fogo)
                return 1.5;

            // Luz > Trevas (sentido único)
            if (atacante == Elemento.Luz &&
                defensor == Elemento.Trevas)
                return 1.5;

            // Desvantagem
            if (atacante == Elemento.Gelo &&
                defensor == Elemento.Fogo)
                return 0.75;

            if (atacante == Elemento.Raio &&
                defensor == Elemento.Gelo)
                return 0.75;

            if (atacante == Elemento.Agua &&
                defensor == Elemento.Raio)
                return 0.75;

            if (atacante == Elemento.Terra &&
                defensor == Elemento.Agua)
                return 0.75;

            if (atacante == Elemento.Vento &&
                defensor == Elemento.Terra)
                return 0.75;

            if (atacante == Elemento.Fogo &&
                defensor == Elemento.Vento)
                return 0.75;

            // Trevas perde pra Luz
            if (atacante == Elemento.Trevas &&
                defensor == Elemento.Luz)
                return 0.75;

            return 1.0;
        }
    }
}