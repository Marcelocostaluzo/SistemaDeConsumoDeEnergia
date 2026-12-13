using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Exceptions;
using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Model;
using SistemaDeConsumoDeEnergia.Service;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuNovoAparelho
{
    public static void Executar(RegistroAparelho aparelhos) 
    {
        MensagemHelper.Executar("Novo aparelho\n", true, false);
        string nome = StringHelper.Executar("Digite o nome do aparelho");
        Voltagem voltagem;
        Aparelho aparelho;
        decimal watts;

        while (true) 
        {
            try
            {
                voltagem = SelecaoDeVoltagem.Executar();
                watts = DecimalHelper.Executar("\nDigite a potência do aparelho");
                aparelho = CriarNovoAparelho.Executar(nome, voltagem, watts);
                aparelhos.Adicionar(aparelho);
                break;

            }
            catch (RegrasDeAparelhoException ex) 
            {
                MensagemHelper.Executar($"{ex.Message}", true, true);
            }
            catch (ArgumentException ex) 
            {
                MensagemHelper.Executar($"{ex.Message}", true, true);
            }
        } 
    }   
}
