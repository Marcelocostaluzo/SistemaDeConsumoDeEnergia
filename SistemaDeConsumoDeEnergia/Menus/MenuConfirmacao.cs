using SistemaDeConsumoDeEnergia.Helpers;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuConfirmacao
{
    public static bool Executar(string nome) 
    {
        char confirma = CharHelper.Executar($"Remover {nome}? ");
        if (confirma == 'S') return true;
        else return false;
    }
}
