namespace SistemaDeConsumoDeEnergia.Helpers;

public class CriaMenuHelper
{
    public static void Executar(string[] opcoes) 
    {
        for (int i = 0; i < opcoes.Length; i++) 
        {
            Console.WriteLine($"[{i + 1}] {opcoes[i]}");
        }
    }
}
