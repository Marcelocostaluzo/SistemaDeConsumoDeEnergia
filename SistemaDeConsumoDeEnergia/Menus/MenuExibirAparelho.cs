using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Helpers;
using SistemaDeConsumoDeEnergia.Model;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuExibirAparelho
{
    public static void Executar(Aparelho aparelho, bool log) 
    {
        if (log)
            MensagemHelper.Executar(
                $"\n{"Nome",-24} | {"Voltagem",-8} | {"Potência",-10}\n" +
                new string('-', 114), false, false
                );

        Console.WriteLine(
            $"{aparelho.Nome,-24} | " +
            $"{aparelho.Voltagem,-8} | " +
            $"{FormatarNumeroHelper.Executar(aparelho.Watts, Unidade.Watt),-10}");
    }
}
