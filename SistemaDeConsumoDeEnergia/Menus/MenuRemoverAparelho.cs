using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Model;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuRemoverAparelho
{
    private static void ConfirmarERemover(RegistroAparelho aparelhos, Aparelho? aparelho)
    {
        if (aparelho is null)
        {
            MensagemHelper.Executar("\nAparelho não encontrado.", false, true);
            return;
        }
        if (!MenuConfirmacao.Executar(aparelho.Nome))
        {
            MensagemHelper.Executar("\nRemoção cancelada.", false, true);
            return;
        }
        aparelhos.Remover(aparelho);
        MensagemHelper.Executar("\nAparelho removido com sucesso.", false, true);
    }

    private static void RemoverComIndice(RegistroAparelho aparelhos) 
    {
        MensagemHelper.Executar("A fazer...", true, true);
    }

    private static void RemoverComNome(RegistroAparelho aparelhos) 
    {
        MensagemHelper.Executar("Remover aparelho com nome: \n", true, false);
        string nome = StringHelper.Executar("Digite o nome do aparelho");
        ConfirmarERemover(aparelhos, aparelhos.Buscar(nome));
    }

    public static void Executar(RegistroAparelho aparelhos)
    {
        string[] opcoes = ["Remover com nome", "Remover pela lista"];

        if (aparelhos.Quantidade == 0) 
        {
            MensagemHelper.Executar("A lista de aparelhos está vazia!", true, true); 
            return;
        }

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
