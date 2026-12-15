using SistemaDeConsumoDeEnergia.Model;

namespace SistemaDeConsumoDeEnergia.Service;

public class RemoverAparelho
{
    public static bool PorNome(RegistroAparelho aparelhos, string nome) => aparelhos.Remover(nome);

    public static bool PorPosicao(RegistroAparelho aparelhos, int posicao) 
    {
        if (posicao < 1 || posicao > aparelhos.Quantidade) return false;
        return aparelhos.Remover(aparelhos.Aparelhos[posicao - 1]);
    }
}
