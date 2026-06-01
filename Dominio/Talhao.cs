namespace PrevisaoSafra.Dominio;

/// <summary>Cultura agrícola monitorada.</summary>
public enum Cultura
{
    Soja,
    Milho,
    Cafe,
    CanaDeAcucar
}

/// <summary>
/// CLASSE PARTIAL (parte 1/2): área produtiva monitorada.
/// A definição é dividida em dois arquivos: aqui ficam os dados/estado;
/// em Talhao.Calculo.cs ficam os métodos de cálculo. Útil para separar
/// responsabilidades mantendo uma única classe coesa.
/// </summary>
public partial class Talhao
{
    private readonly List<Medicao> _historicoNdvi = new();
    private readonly List<Medicao> _historicoChuva = new();

    public string Nome { get; }
    public Cultura Cultura { get; }
    public double AreaHectares { get; }
    public Coordenada Local { get; }

    public IReadOnlyList<Medicao> HistoricoNdvi => _historicoNdvi;
    public IReadOnlyList<Medicao> HistoricoChuva => _historicoChuva;

    public Talhao(string nome, Cultura cultura, double areaHectares, Coordenada local)
    {
        Nome = nome;
        Cultura = cultura;
        AreaHectares = areaHectares;
        Local = local;
    }

    public void RegistrarNdvi(Medicao m) => _historicoNdvi.Add(m);
    public void RegistrarChuva(Medicao m) => _historicoChuva.Add(m);
}
