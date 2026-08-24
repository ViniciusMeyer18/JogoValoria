using Valoria.Models;
using Valoria.UI;

namespace Valoria
{
    public class Game
    {
        public void Iniciar()
        {
            var menuPrincipal = new MenuPrincipal();
            Jogador? jogador = menuPrincipal.Iniciar();

            if (jogador == null)
                return; // jogador escolheu sair no menu inicial

            var menuCidade = new MenuCidade();
            menuCidade.Abrir(jogador);
        }
    }
}