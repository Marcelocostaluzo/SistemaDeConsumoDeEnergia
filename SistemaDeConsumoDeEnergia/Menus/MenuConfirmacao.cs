using SistemaDeConsumoDeEnergia.Helpers;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuConfirmacao
{
    public static bool Executar(string nome) 
    {
        char confim = CharHelper.Executar($"Remover {nome} ");
        if (confim == 'S') return true;
        else return false;
    }
}
