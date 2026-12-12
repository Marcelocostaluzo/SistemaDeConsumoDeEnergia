namespace SistemaDeConsumoDeEnergia.Helpers;

public class MensagemHelper
{
    public static void Executar(string mensagem, bool limpar, bool pausar) 
    {
        if (limpar) Console.Clear();
        Console.WriteLine(mensagem);
        if (pausar) 
        {
            Console.WriteLine("\nDigite qualquer tecla para continuar.");
            Console.ReadKey();
        }
    }
}
