using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Model;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuListarAparelhos
{
    public static void Executar(RegistroAparelho aparelhos) 
    {
        MensagemHelper.Executar($"{aparelhos.Nome}: \n", true, false);

        if (aparelhos.Quantidade == 0) MensagemHelper.Executar("A lista está vazia.", true, false);

        int count = 0;
        foreach (var aparelho in aparelhos.Aparelhos) 
        {
            if (count == 0) MenuExibirAparelho.Executar(aparelho, true);
            else MenuExibirAparelho.Executar(aparelho, false);
            count++;
        }
        MensagemHelper.Executar("", false, true);
        
    }
}
