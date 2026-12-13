using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Model;

namespace SistemaDeConsumoDeEnergia.Menus;
public class MenuExibirAnalise
{
    private static string NomeDaBandeira(Bandeira bandeira)
    {
        string nome = bandeira switch
        {
            Bandeira.Verde => "verde",
            Bandeira.Amarela => "amarela",
            Bandeira.VermelhaUm => "vermelha 1",
            Bandeira.VermelhaDois => "vermelha 2",
            _ => throw new ArgumentOutOfRangeException(nameof(bandeira))
        };

        return nome;
    }
    public static void Executar(AnaliseConsumo analise, bool log)
    {
        string bandeira = NomeDaBandeira(analise.Bandeira);

        if (log)
            MensagemHelper.Executar(
                $"\n{"Nome",-24} | {"Voltagem",-8} | {"Potência",-10} | {"Horas de uso",-14} | {"kWh/Mês",-10} | {"Bandeira",-12} | {"Custo",-10}\n" +
                new string('-', 114), false, false
                );

        Console.WriteLine(
            $"{analise.NomeAparelho,-24} | " +
            $"{analise.Voltagem, -8} | " +
            $"{FormatarNumeroHelper.Executar(analise.Watts, Unidade.Watt),-10} | " +
            $"{analise.HorasPorDia + " h",-14} | " +
            $"{FormatarNumeroHelper.Executar(analise.KwhNoMes, Unidade.Kwh),-10} | " +
            $"{bandeira,-12} | " +
            $"{FormatarNumeroHelper.Executar(analise.CustoComTributos, Unidade.Real),-10}");
    }
}
