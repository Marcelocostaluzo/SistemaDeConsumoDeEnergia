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
        while (true) 
        {
            try
            {
                MensagemHelper.Executar("Novo aparelho\n", true, false);
                string nome = StringHelper.Executar("Digite o nome do aparelho");
                Voltagem voltagem = SelecaoDeVoltagem.Executar();
                decimal watts = DecimalHelper.Executar("\nDigite a potência do aparelho");
                var aparelho = CriarNovoAparelho.Executar(nome, voltagem, watts);
                aparelhos.Adicionar(aparelho);
                MensagemHelper.Executar("Aparelho criado com sucesso", true, true);
                break;

            }
            catch (RegrasDeAparelhoException ex)
            {
                MensagemHelper.Executar($"{ex.Message}", true, true);
            }
            catch (RegrasDeRegistroAparelhoException ex) 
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
