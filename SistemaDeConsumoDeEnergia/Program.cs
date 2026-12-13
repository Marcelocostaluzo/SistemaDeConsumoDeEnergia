using SistemaDeConsumoDeEnergia.Menus;
using SistemaDeConsumoDeEnergia.Model;

namespace SistemaDeConsumoDeEnergia;

public class Program 
{
    public static void Main() 
    {
        RegistroAparelho aparelhos = new();

        MenuPrincipal.Executar(aparelhos);
    }
}
