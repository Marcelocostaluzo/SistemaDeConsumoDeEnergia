using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Model;

namespace SistemaDeConsumoDeEnergia.Service;

public class AnalisarConsumo
{
    public static AnaliseConsumo Executar(Aparelho aparelho, decimal horasPorDia, Bandeira bandeira) 
    {
        decimal kwh = aparelho.KwhNoMes(horasPorDia);
        decimal custoComBandeira = CalcularCustoComBandeira.Executar(kwh, bandeira); // calcula o custo de acordo com a bandeira
        decimal custoComTributos = CalcularCustoComTributos.Executar(custoComBandeira); // calcula o custo de acordo com os tributos

        return new AnaliseConsumo(
            aparelho.Nome, aparelho.Voltagem, aparelho.Watts,
            horasPorDia, bandeira, kwh, custoComTributos, DateTime.Now);
    }
}
