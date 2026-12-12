namespace SistemaDeConsumoDeEnergia.Exceptions;

public class NomeNaoPodeSerNuloOuVazioException : Exception
{
    public NomeNaoPodeSerNuloOuVazioException(string message) : base(message) { }
}

public class WattsInvalidoException : Exception 
{
    public WattsInvalidoException(string message) : base(message) { }
}

public class HoraInvalidaException : Exception 
{
    public HoraInvalidaException(string message) : base(message) { }
}
