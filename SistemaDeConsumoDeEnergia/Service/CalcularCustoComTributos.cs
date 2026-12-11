namespace SistemaDeConsumoDeEnergia.Service;

public class CalcularCustoComTributos
{
    const decimal AliquotaIcms = 0.23m;
    const decimal AliquotaPisCofins = 0.032m;

    public static decimal Executar(decimal custoSemTributos)
        => custoSemTributos / (1 - AliquotaIcms - AliquotaPisCofins);
}
