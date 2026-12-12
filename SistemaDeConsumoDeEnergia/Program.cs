using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Menus;

namespace SistemaDeConsumoDeEnergia;

public class Program 
{
    // -------------------------------------------------------------------------------------------------
    public static void Main() 
    {
        while (true) 
        {
            MenuAparelho.NovoAparelho();

            char escolha = CharHelper.Executar();
            if (escolha == 'S') continue;
            else if (escolha == 'N') break;
        }
    }
}
