using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Model;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuBuscaAparelho
{
    private static void BuscarPorTrecho(RegistroAparelho aparelhos) 
    {
        MensagemHelper.Executar("Busca por trecho: \n", true, false);
        string nome = StringHelper.Executar("Digite um trecho do aparelho");
        var aparelhoPorTrecho = aparelhos.BuscarPorTrecho(nome);
        if (aparelhoPorTrecho.Count != 0)
        {
            int count = 0;
            foreach (var aparelho in aparelhoPorTrecho)
            {
                if (count == 0) MenuExibirAparelho.Executar(aparelho, true);
                else MenuExibirAparelho.Executar(aparelho, false);
                count++;
            }
            MensagemHelper.Executar("", false, true);
        }
        else 
        {
            MensagemHelper.Executar("Trecho não encontrado.", true, true);
        }
    }
    private static void BuscarPorNome(RegistroAparelho aparelhos) 
    {
        MensagemHelper.Executar("Busca por nome: \n", true, false);
        string nome = StringHelper.Executar("Digite o nome do aparelho");
        var aparelho = aparelhos.Buscar(nome);
        if (aparelho != null)
        {
            MenuExibirAparelho.Executar(aparelho, true);
            MensagemHelper.Executar("", false, true);
        }
        else
        {
            MensagemHelper.Executar("Aparelho não encontrado.", true, true);
        }
    }

    public static void Executar(RegistroAparelho aparelhos) 
    {
        string[] opcoes = ["Buscar por nome do aparelho", "Buscar por tercho"];

        while (true) 
        {
            MensagemHelper.Executar("Opções de busca: \n", true, false);
            CriaMenuHelper.Executar(opcoes);
            int escolha = InteiroHelper.Executar("\nEscolha uma das opções");
            switch (escolha) 
            {
                case 1: BuscarPorNome(aparelhos); return;
                case 2: BuscarPorTrecho(aparelhos); return;
                default: MensagemHelper.Executar("Opção inválida.", true, true); break;
            }
        }
    }
}
