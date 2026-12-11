namespace SistemaDeConsumoDeEnergia.Helpers;

public class InteiroHelper
{
    public static int Executar(string mensagem) 
    {
        while (true) 
        {
            Console.Write($"{mensagem}: ");
            if (int.TryParse(Console.ReadLine(), out int analize) && analize > 0) 
            {
                int valido = analize;
                return valido;
            }
            Console.WriteLine("[ERRO] Campo inválido. \nTente novamente\n");
        }
    }
}
