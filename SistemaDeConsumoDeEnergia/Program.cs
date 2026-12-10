using System.Globalization;

namespace SistemaDeConsumoDeEnergia;

public class Program 
{
    // Ajudante ----------------------------------------------------------------------------------------
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    public static string FormatarNumero(decimal valor, Unidade unidade) => unidade switch
    {
        Unidade.Real => valor.ToString("C2", PtBr),
        Unidade.Kwh => $"{valor.ToString("0.##", PtBr)} kWh",
        Unidade.Watt => $"{valor.ToString("0.##", PtBr)} W",
        _ => throw new ArgumentException("Unidade inválida.")
    };



    // -------------------------------------------------------------------------------------------------
    private const int Dias = 30;
    public static decimal TranformaPotenciaEmKwh(decimal potenciaW, decimal horas) => potenciaW * horas * Dias / 1000;



    // calculo de custo de energia ---------------------------------------------------------------------
    const decimal TarifaKwh = 0.8888m;
    public static decimal CalcularCusto(decimal kwh) => kwh * TarifaKwh;
    public static decimal CalcularCustoComBandeira(decimal kwh, int bandeira)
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

    const decimal AliquotaIcms = 0.23m;
    const decimal AliquotaPisCofins = 0.032m;

    public static decimal CalcularCustoComTributos(decimal custoSemTributos)
        => custoSemTributos / (1 - AliquotaIcms - AliquotaPisCofins);



    // -------------------------------------------------------------------------------------------------
    public static void Main() 
    {
        while (true) 
        {
            Console.Clear();
            Console.WriteLine("Hello World!");

            Console.Write("\nDigite o nome do aparelho: ");
            string Nome = Console.ReadLine()!;

            Console.Write("\nDigite a potência do aparelho: ");
            decimal potenciaW = decimal.Parse(Console.ReadLine()!);

            Console.Write("\nQuantas horas de uso por dia: ");
            decimal horas = decimal.Parse(Console.ReadLine()!);
               

            decimal KwhNoMes = TranformaPotenciaEmKwh(potenciaW, horas); // transforma potência em kWh
            decimal custoComBandeira = CalcularCustoComBandeira(KwhNoMes, 1); // calcula o custo de acordo com a bandeira
            decimal custoComTributos = CalcularCustoComTributos(custoComBandeira); // calcula o custo de acordo com os tributos


            Console.WriteLine(
                $"\n{"Nome", -24} | {"Potência", -15} | {"Horas de uso", -14} | {"kWh/Mês", -10} | {"Custo", -10}\n" +
                new string('-', 88) +
                $"\n{Nome, -24} | " +
                $"{FormatarNumero(potenciaW, Unidade.Watt), -15} | " +
                $"{horas + " h", -14} | " +
                $"{FormatarNumero(KwhNoMes, Unidade.Kwh), -10} | " +
                $"{FormatarNumero(custoComTributos, Unidade.Real), -10}");

            Console.Write("\nContinuar[S/N]: ");
            char cont = char.Parse(Console.ReadLine()!);
            if (cont == 'N' || cont == 'n') break;
        }
    }
}

public enum Unidade 
{
    Real,
    Kwh,
    Watt
}
