using SistemaDeConsumoDeEnergia.Model;

namespace SistemaDeConsumoDeEnergia.Service;

public class RemoverAparelho
{
    public static bool Executar(RegistroAparelho aparelhos, string? nome, int indice) 
    {
        if (nome != null)
        {
            return aparelhos.Remover(nome);
        }
        else if (indice != -1)
        {
            var aparelho = aparelhos.Aparelhos[indice - 1];
            return aparelhos.Remover(aparelho);
        }
        else 
        {
            throw new ArgumentException("[ERRO]");
        }
    }
}
