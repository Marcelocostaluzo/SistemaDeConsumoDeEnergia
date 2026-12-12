using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Exceptions;
using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Model;
using SistemaDeConsumoDeEnergia.Service;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuAparelho
{
    public static void NovoAparelho() 
    {
        while (true) 
        {
            try
            {
                MensagemHelper.Executar("Novo aparelho\n", true, false);
                string nome = StringHelper.Executar("Digite o nome do aparelho");
                Voltagem voltagem = SelecaoDeVoltagem.Executar();
                decimal watts = DecimalHelper.Executar("\nDigite a potência do aparelho");

                Aparelho aparelho = CriarNovoAparelho.Executar(nome, voltagem, watts);
                DefinindoHoraPorDia(aparelho);
                break;
            }
            catch (ArgumentException ex)
            {
                MensagemHelper.Executar($"{ex.Message}", true, true);
            }
            catch (WattsInvalidoException ex)
            {
                MensagemHelper.Executar($"{ex.Message}", true, true);
            }
            catch (NomeNaoPodeSerNuloOuVazioException ex) 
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
                aparelho.RecebeHoraPorDia(DecimalHelper.Executar("\nQuantas horas de uso por dia"));
                DefinindoBandeira(aparelho);
                break;
            }
            catch (HoraInvalidaException ex) 
            {
                MensagemHelper.Executar($"{ex.Message}", true, true);
            }
        }
    }

    private static void DefinindoBandeira(Aparelho aparelho) 
    {
        while (true) 
        {
            try
            {
                aparelho.RecebeBandeira(MenuSelecaoDeBandeira.Executar());
                MenuExibirAparelho.Executar(aparelho);
                break;
            }
            catch (ArgumentException ex) 
            {
                MensagemHelper.Executar($"{ex.Message}", true, true);
            }   
        }
    }
}
