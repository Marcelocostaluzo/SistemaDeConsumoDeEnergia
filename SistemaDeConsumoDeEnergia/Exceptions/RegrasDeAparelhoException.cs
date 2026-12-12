namespace SistemaDeConsumoDeEnergia.Exceptions;

public class RegrasDeAparelhoException : Exception
{
    public RegrasDeAparelhoException(string message) : base(message) { }
}

public class NomeNaoPodeSerNuloOuVazioException : RegrasDeAparelhoException
{
    public NomeNaoPodeSerNuloOuVazioException(string message) : base(message) { }
}

public class WattsInvalidoException : RegrasDeAparelhoException 
{
    public WattsInvalidoException(string message) : base(message) { }
}

public class HoraInvalidaException : RegrasDeAparelhoException 
{
    public HoraInvalidaException(string message) : base(message) { }
}
