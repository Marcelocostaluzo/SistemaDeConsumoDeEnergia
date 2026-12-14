using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Exceptions;
using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Model;
using SistemaDeConsumoDeEnergia.Service;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuEstimarCusto
{
    private static void DefinindoBandeira(Aparelho aparelho, decimal horaPorDia)
    {
        while (true)
        {
            try
            {
                Bandeira bandeira = MenuSelecaoDeBandeira.Executar();
                AnaliseConsumo analise = AnalisarConsumo.Executar(aparelho, horaPorDia, bandeira);
                MenuExibirAnalise.Executar(analise, true);
                MensagemHelper.Executar("", false, true);
                break;
            }
            catch (ArgumentException ex)
            {
                MensagemHelper.Executar($"{ex.Message}", true, true);
            }
        }
    }

    private static void DefinindoHoraPorDia(Aparelho aparelho)
    {
        while (true)
        {
            try
            {
                decimal horaPorDia = DecimalHelper.Executar("\nQuantas horas de uso por dia");
                aparelho.ValidarHoras(horaPorDia);
                DefinindoBandeira(aparelho, horaPorDia);
                break;
            }
            catch (HoraInvalidaException ex)
            {
                MensagemHelper.Executar($"{ex.Message}", false, true);
            }
        }
    }
    public static void Executar(RegistroAparelho aparelhos)
    {
        MensagemHelper.Executar("Estimar custo: \n", true, false);
        string nome = StringHelper.Executar("Digite o nome do aparelho");
        var aparelho = aparelhos.Buscar(nome);
        if (aparelho != null)
        {
            DefinindoHoraPorDia(aparelho);
        }
        else
        {
            MensagemHelper.Executar("Aparelho não encontrado.", true, true);
        }
    }
}
