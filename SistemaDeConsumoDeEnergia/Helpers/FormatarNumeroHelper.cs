using SistemaDeConsumoDeEnergia.Enums;
using System.Globalization;

namespace SistemaDeConsumoDeEnergia.Helpers;

public class FormatarNumeroHelper
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");
    public static string Executar(decimal valor, Unidade unidade) => unidade switch
    {
        Unidade.Real => valor.ToString("C2", PtBr),
        Unidade.Kwh => $"{valor.ToString("0.##", PtBr)} kWh",
        Unidade.Watt => $"{valor.ToString("0.##", PtBr)} W",
        _ => throw new ArgumentException("Unidade inválida.")
    };
}
