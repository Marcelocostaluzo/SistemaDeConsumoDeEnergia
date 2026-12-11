namespace SistemaDeConsumoDeEnergia.Helpers;

public class StringHelper
{
    public static string Executar(string mensagem) 
    {
        while (true) 
        {
            Console.Write($"{mensagem}: ");
            string analize = Console.ReadLine()!;
            if (!string.IsNullOrWhiteSpace(analize)) 
            {
                string valida = analize.Trim();
                return valida;
            }
            Console.WriteLine("[ERRO] Campo de texto invalido. \nTente novamente\n");
        }
    }
}
