using SistemaDeConsumoDeEnergia.Enums;

namespace SistemaDeConsumoDeEnergia.Service;

public class CalcularCustoComBandeira
{
    const decimal TarifaKwh = 0.8888m;
    public static decimal CalcularCusto(decimal kwh) => kwh * TarifaKwh;
    public static decimal Executar(decimal kwh, Bandeira bandeira)
    {
        decimal adicionalPorKwh = bandeira switch
        {
            Bandeira.Verde => 0.00m,     // verde
            Bandeira.Amarela => 0.01885m,  // amarela
            Bandeira.VermelhaUm => 0.04463m,  // vermelha 1
            Bandeira.VermelhaDois => 0.07877m,  // vermelha 2
            _ => throw new ArgumentException("Bandeira inválida")
        };

        return CalcularCusto(kwh) + kwh * adicionalPorKwh;
    }
}
