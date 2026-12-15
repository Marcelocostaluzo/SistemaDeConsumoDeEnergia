using SistemaDeConsumoDeEnergia.Exceptions;
using SistemaDeConsumoDeEnergia.Menus;

namespace SistemaDeConsumoDeEnergia.Model;

public class RegistroAparelho
{
    private readonly List<Aparelho> _aparelhos = new();
    private string _nome = string.Empty;

    public RegistroAparelho(string nome = "Meus aparelhos") 
    {
        Nome = nome;
    }

    public string Nome 
    {
        get => _nome;
        set 
        {
            if (string.IsNullOrEmpty(value)) 
                throw new NomeDaListaNaoPodeSerVazioException("O nome da lista não pode ser vazio.");
            _nome = value;
        }
    }

    public IReadOnlyList<Aparelho> Aparelhos => _aparelhos;

    public int Quantidade => _aparelhos.Count;

    public void Adicionar(Aparelho aparelho) 
    {
        ArgumentNullException.ThrowIfNull(aparelho);
        if (_aparelhos.Any(a => a.Nome.Equals(aparelho.Nome.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new AparelhoJaAdicionadoException("Já existe um aparelho com esse nome");
        _aparelhos.Add(aparelho);
    }

    public Aparelho? Buscar(string nome)
        => _aparelhos.FirstOrDefault(a => a.Nome.Equals(nome.Trim(), StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<Aparelho> BuscarPorTrecho(string trecho) 
    {
        if (string.IsNullOrWhiteSpace(trecho)) return Array.Empty<Aparelho>();

        return _aparelhos
            .Where(a => a.Nome.Contains(trecho.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public bool Remover(Aparelho aparelho) 
    {
        if (MenuConfirmacao.Executar(aparelho.Nome))
        {
            return _aparelhos.Remove(aparelho);
        }
        else 
        {
            return false;
        }
    } 

    public bool Remover(string nome)
    {
        var aparelho = Buscar(nome);
        if (aparelho != null && MenuConfirmacao.Executar(aparelho.Nome))
        {
            return _aparelhos.Remove(aparelho);
        }
        else
        {
            return false;
        }
    }
}
