using System.Collections.Generic;

namespace Valoria.Utils
{
    // Sorteia itens de uma lista sem repetir até esgotar todas as opções.
    public class SelecionadorSemRepeticao<T>
    {
        private readonly List<T> _itens;
        private readonly List<T> _restantes;
        private T? _ultimoUsado;

        public SelecionadorSemRepeticao(IEnumerable<T> itens)
        {
            _itens = new List<T>(itens);
            _restantes = new List<T>();
        }

        public T Proximo()
        {
            if (_restantes.Count == 0)
            {
                _restantes.AddRange(_itens);
                Embaralhar(_restantes);

                if (_restantes.Count > 1 && _restantes[0]!.Equals(_ultimoUsado))
                {
                    (_restantes[0], _restantes[1]) = (_restantes[1], _restantes[0]);
                }
            }

            int ultimoIndice = _restantes.Count - 1;
            T escolhido = _restantes[ultimoIndice];
            _restantes.RemoveAt(ultimoIndice);
            _ultimoUsado = escolhido;

            return escolhido;
        }

        private static void Embaralhar(List<T> lista)
        {
            for (int i = lista.Count - 1; i > 0; i--)
            {
                int j = Randomizador.Numero(0, i);
                (lista[i], lista[j]) = (lista[j], lista[i]);
            }
        }
    }
}