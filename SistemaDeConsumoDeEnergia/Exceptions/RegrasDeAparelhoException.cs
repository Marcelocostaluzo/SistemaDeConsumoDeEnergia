namespace SistemaDeConsumoDeEnergia.Exceptions;

public class NomeNaoPodeSerNuloOuVazio : Exception
{
    public NomeNaoPodeSerNuloOuVazio(string message) : base(message) { }
}

public class WattsInvalidoException : Exception 
{
    public WattsInvalidoException(string message) : base(message) { }
}

public class HoraInvalidaException : Exception 
{
    public HoraInvalidaException(string message) : base(message) { }
}
