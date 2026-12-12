namespace SistemaDeConsumoDeEnergia.Helpers;

public class CharHelper
{
    public static char Executar() 
    {
        while (true) 
        {
            Console.Write("\nContinuar[S/N]: ");
            char cont = char.Parse(Console.ReadLine()!.ToUpper());
            if (cont == 'N') return 'N';
            if (cont == 'S') return 'S';
            Console.WriteLine("[ERRO] Escolha entre S ou N. \nTente novamente.");
        }
    }
}
