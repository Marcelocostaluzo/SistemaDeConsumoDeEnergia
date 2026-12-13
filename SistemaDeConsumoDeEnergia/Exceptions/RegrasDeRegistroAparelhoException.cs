namespace SistemaDeConsumoDeEnergia.Exceptions;

public class RegrasDeRegistroAparelhoException : Exception
{
    public RegrasDeRegistroAparelhoException(string message) : base(message) { }
}

public class NomeDaListaNaoPodeSerVazioException : RegrasDeRegistroAparelhoException 
{
    public NomeDaListaNaoPodeSerVazioException(string message) : base(message) { }
}
