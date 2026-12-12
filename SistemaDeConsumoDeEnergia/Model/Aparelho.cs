using SistemaDeConsumoDeEnergia.Enums;
using SistemaDeConsumoDeEnergia.Exceptions;

namespace SistemaDeConsumoDeEnergia.Model;

public class Aparelho
{
    private const int DiasNoMes = 30;
    private string _nome = string.Empty;
    public Aparelho(string nome, Voltagem voltagem, decimal watts)
    {
        if (voltagem is Voltagem.V127 && watts > 1270) throw new WattsInvalidoException("Potência está acima da permitida. \nPotência máxima: 1.270 W");
        if (voltagem is Voltagem.V220 && watts > 2200) throw new WattsInvalidoException("Potência está acima da permitida. \nPotência máxima: 2.200 W");

        Nome = nome;
        Voltagem = voltagem;
        Watts = watts;
    }

    public string Nome
    {
        get => _nome;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) 
                throw new NomeNaoPodeSerNuloOuVazioException("Nome não pode ser vazio ou nulo.");
            _nome = value;
        }
    }

    public Voltagem Voltagem { get; private set; }
    public decimal Watts { get; private set; }
    public decimal HorasPorDia { get; private set; }
    public Bandeira Bandeira { get; private set; }

    public decimal KwhNoMes() => KwhNoMes(HorasPorDia);

    public decimal KwhNoMes(decimal horasPorDia)
    {
        ValidarHoras(horasPorDia);
        return Watts * horasPorDia * DiasNoMes / 1000;
    }

    public void RecebeBandeira(Bandeira bandeira) => Bandeira = bandeira;

    public void RecebeHoraPorDia(decimal horas) 
    {
        ValidarHoras(horas);
        HorasPorDia = horas;
    }

    private static void ValidarHoras(decimal horas) 
    {
        if (horas < 0 || horas > 24) throw new HoraInvalidaException("As horas por dia devem estar entre 0 e 24.");
    }
}
