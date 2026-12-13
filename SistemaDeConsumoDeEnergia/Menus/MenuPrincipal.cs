using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Model;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuPrincipal
{
    public static void Executar(RegistroAparelho aparelhos) 
    {
        string[] opcoes = ["Novo aparelho", "Estimar custo" , "Buscar aparelho", "Listar aparelho", "Remover aparelho", "Sair"];

        while (true) 
        {
            MensagemHelper.Executar("Menu Principal\n", true, false);
            CriaMenuHelper.Executar(opcoes);
            int escolha = InteiroHelper.Executar("\nEscolha um das opções");
            switch (escolha) 
            {
                case 1: MenuNovoAparelho.Executar(aparelhos); break;
                case 2: MenuEstimarCusto.Executar(aparelhos); break;
                case 3: MenuBuscaAparelho.Executar(aparelhos); break;
                case 4: MenuListarAparelhos.Executar(aparelhos); break;
                case 5: MensagemHelper.Executar("Remover aparelho", true, true); break;
                case 6: MensagemHelper.Executar("Saindo", true, true); return;
                default: MensagemHelper.Executar("Opção inválida", true, true); break;
            }
        }
    }
}
