using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Helpers;

namespace SistemaDeConsumoDeEnergia.Menus;

public class SelecaoDeVoltagem
{
    public static Voltagem Executar()
    {
        string[] opcoes = ["V127", "V220"];
        Console.WriteLine("\nVoltagem:\n");
        CriaMenuHelper.Executar(opcoes);
        int escolha = InteiroHelper.Executar("\nEscolha uma das opções");
        switch (escolha)
        {
            case 1: return Voltagem.V127;
            case 2: return Voltagem.V220;
            default: throw new ArgumentException("Opção inválida.");
        }
    }
}
