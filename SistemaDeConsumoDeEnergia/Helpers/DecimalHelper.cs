using System.Globalization;

namespace SistemaDeConsumoDeEnergia.Helpers;

public class DecimalHelper
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");
    public static decimal Executar(string mensagem) 
    {
        while (true) 
        {
            Console.Write($"{mensagem}: ");
            if (decimal.TryParse(Console.ReadLine(),
                NumberStyles.AllowDecimalPoint, PtBr, out decimal analize) && analize > 0)
            {
                decimal valido = analize;
                return valido;
            }
            Console.WriteLine("[ERRO] Campo inválido. \nTente novamente\n");
        }
    }
}
