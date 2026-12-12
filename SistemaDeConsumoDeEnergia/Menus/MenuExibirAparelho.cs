using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Model;
using SistemaDeConsumoDeEnergia.Service;

namespace SistemaDeConsumoDeEnergia.Menus;
public class MenuExibirAparelho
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
    public static void Executar(Aparelho aparelho)
    {
        decimal custoComBandeira = CalcularCustoComBandeira.Executar(aparelho.KwhNoMes(), aparelho.Bandeira); // calcula o custo de acordo com a bandeira
        decimal custoComTributos = CalcularCustoComTributos.Executar(custoComBandeira); // calcula o custo de acordo com os tributos

        string bandeira = NomeDaBandeira(aparelho.Bandeira);
        MensagemHelper.Executar("Exibindo detalhes de aparelho: \n", true, false);
        Console.WriteLine(
            $"\n{"Nome",-24} | {"Voltagem", -8} | {"Potência",-10} | {"Horas de uso",-14} | {"kWh/Mês",-10} | {"Bandeira",-12} | {"Custo",-10}\n" +
            new string('-', 114) +
            $"\n{aparelho.Nome,-24} | " +
            $"{aparelho.Voltagem, -8} | " +
            $"{FormatarNumeroHelper.Executar(aparelho.Watts, Unidade.Watt),-10} | " +
            $"{aparelho.HorasPorDia + " h",-14} | " +
            $"{FormatarNumeroHelper.Executar(aparelho.KwhNoMes(), Unidade.Kwh),-10} | " +
            $"{bandeira,-12} | " +
            $"{FormatarNumeroHelper.Executar(custoComTributos, Unidade.Real),-10}");
    }
}
