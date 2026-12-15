using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Model;
using SistemaDeConsumoDeEnergia.Service;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuRemoverAparelho
{
    private static void RemoverComIndice(RegistroAparelho aparelhos) 
    {
        MensagemHelper.Executar("A fazer...", true, true);
    }
    private static void RemoverComNome(RegistroAparelho aparelhos) 
    {
        try
        {
            MensagemHelper.Executar("Remover aparelho com nome: \n", true, false);
            string nomeAparelho = StringHelper.Executar("Digite o nome do aparelho");
            bool status = RemoverAparelho.Executar(aparelhos, nomeAparelho, -1);
            if (status == true)
            {
                MensagemHelper.Executar("\nAparelho removido com sucesso.", false, true);
            }
            else
            {
                MensagemHelper.Executar("\nAparelho não pode ser removido. \nO nome digitado não corresponde a um aparelho da lista!", false, true);
            }
        }
        catch (ArgumentException ex)
        {
            MensagemHelper.Executar($"{ex.Message}", true, true);
        }
    }

    public static void Executar(RegistroAparelho aparelhos)
    {
        string[] opcoes = ["Remover com nome", "Remover pela lista"];
        while (true) 
        {
            MensagemHelper.Executar("Opções para remover: \n", true, false);
            CriaMenuHelper.Executar(opcoes);
            int escolha = InteiroHelper.Executar("\nEscolha uma das opções");
            switch (escolha) 
            {
                case 1: RemoverComNome(aparelhos); return;
                case 2: RemoverComIndice(aparelhos); return;
                default: MensagemHelper.Executar("Opção inválida", true, true); break;
            }
        }
    }
}
