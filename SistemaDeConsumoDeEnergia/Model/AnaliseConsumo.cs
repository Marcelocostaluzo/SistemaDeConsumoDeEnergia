using SistemaDeConsumoDeEnergia.Enums;

namespace SistemaDeConsumoDeEnergia.Model;

public record AnaliseConsumo(
    string NomeAparelho,
    Voltagem Voltagem,
    decimal Watts,
    decimal HorasPorDia,
    Bandeira Bandeira,
    decimal KwhNoMes,
    decimal CustoComTributos,
    DateTime CalculadoEm);
