using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Model;

namespace SistemaDeConsumoDeEnergia.Service;

public class CriarNovoAparelho
{
    public static Aparelho Executar(string nome, Voltagem voltagem, decimal watts) 
    {
        Aparelho aparelho = new(nome, voltagem, watts);
        return aparelho;
    }
}
