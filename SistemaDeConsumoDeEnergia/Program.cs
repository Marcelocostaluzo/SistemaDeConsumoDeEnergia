using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Service;
using System.Globalization;

namespace SistemaDeConsumoDeEnergia;

public class Program 
{
    // -------------------------------------------------------------------------------------------------
    private const int Dias = 30;
    public static decimal TranformaPotenciaEmKwh(decimal potenciaW, decimal horas) => potenciaW * horas * Dias / 1000;



    // -------------------------------------------------------------------------------------------------
    public static void Main() 
    {
        while (true) 
        {
            Console.Clear();
            Console.WriteLine("Hello World!");

            string Nome = StringHelper.Executar("Digite o nome do aparelho");

            decimal potenciaW = DecimalHelper.Executar("Digite a potência do aparelho", 2200);

            decimal horas = DecimalHelper.Executar("Quantas horas de uso por dia", 24);
               
            decimal KwhNoMes = TranformaPotenciaEmKwh(potenciaW, horas); // transforma potência em kWh
            decimal custoComBandeira = CalcularCustoComBandeira.Executar(KwhNoMes, 1); // calcula o custo de acordo com a bandeira
            decimal custoComTributos = CalcularCustoComTributos.Executar(custoComBandeira); // calcula o custo de acordo com os tributos

            Console.WriteLine(
                $"\n{"Nome", -24} | {"Potência", -15} | {"Horas de uso", -14} | {"kWh/Mês", -10} | {"Custo", -10}\n" +
                new string('-', 88) +
                $"\n{Nome, -24} | " +
                $"{FormatarNumeroHelper.Executar(potenciaW, Unidade.Watt), -15} | " +
                $"{horas + " h", -14} | " +
                $"{FormatarNumeroHelper.Executar(KwhNoMes, Unidade.Kwh), -10} | " +
                $"{FormatarNumeroHelper.Executar(custoComTributos, Unidade.Real), -10}");

            Console.Write("\nContinuar[S/N]: ");
            char cont = char.Parse(Console.ReadLine()!);
            if (cont == 'N' || cont == 'n') break;
        }
    }
}
