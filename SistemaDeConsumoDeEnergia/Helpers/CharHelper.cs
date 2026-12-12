namespace SistemaDeConsumoDeEnergia.Helpers;

public class CharHelper
{
    public static char Executar() 
    {
        while (true) 
        {
            Console.Write("\nContinuar[S/N]: ");
            string resposta = Console.ReadLine()?.Trim().ToUpper() ?? "";
            if (resposta == "S" || resposta == "N") return resposta[0];
            Console.WriteLine("[ERRO] Escolha entre S ou N. \nTente novamente.");
        }
    }
}
