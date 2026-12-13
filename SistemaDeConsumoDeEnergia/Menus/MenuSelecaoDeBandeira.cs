using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Helpers;

namespace SistemaDeConsumoDeEnergia.Menus;

public class MenuSelecaoDeBandeira
{
    public static Bandeira Executar()
    {
        string[] opcoes = ["bandeira verde", "bandeira amarela", "bandeira vermelha 1", "bandeira vermelha 2"];
        Console.WriteLine();
        CriaMenuHelper.Executar(opcoes);
        int escolha = InteiroHelper.Executar("\nEscolha uma das opções");
        switch (escolha)
        {
            case 1: return Bandeira.Verde;
            case 2: return Bandeira.Amarela;
            case 3: return Bandeira.VermelhaUm;
            case 4: return Bandeira.VermelhaDois;
            default: throw new ArgumentException("Opção inválida.");
        }
    }
}
