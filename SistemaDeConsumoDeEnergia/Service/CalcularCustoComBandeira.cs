namespace SistemaDeConsumoDeEnergia.Service;

public class CalcularCustoComBandeira
{
    const decimal TarifaKwh = 0.8888m;
    public static decimal CalcularCusto(decimal kwh) => kwh * TarifaKwh;
    public static decimal Executar(decimal kwh, int bandeira)
    {
        decimal adicionalPorKwh = bandeira switch
        {
            1 => 0.00m,     // verde
            2 => 0.01885m,  // amarela
            3 => 0.04463m,  // vermelha 1
            4 => 0.07877m,  // vermelha 2
            _ => throw new ArgumentException("Bandeira inválida")
        };

        return CalcularCusto(kwh) + kwh * adicionalPorKwh;
    }
}
