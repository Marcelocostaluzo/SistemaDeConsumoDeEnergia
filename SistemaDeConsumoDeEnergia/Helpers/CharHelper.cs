namespace SistemaDeConsumoDeEnergia.Helpers;

public class CharHelper
{
    public static char Executar(string mensagem) 
    {
        while (true) 
        {
            Console.Write($"\n{mensagem}[S/N]: ");
            string resposta = Console.ReadLine()?.Trim().ToUpper() ?? "";
            if (resposta == "S" || resposta == "N") return resposta[0];
            Console.WriteLine("[ERRO] Escolha entre S ou N. \nTente novamente.");
        }
    }
}
