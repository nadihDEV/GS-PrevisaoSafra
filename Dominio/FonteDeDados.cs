using PrevisaoSafra.Excecoes;

namespace PrevisaoSafra.Dominio;

/// <summary>
/// CLASSE ABSTRATA: contrato comum a qualquer fonte de dados (satélite, estação climática...).
/// Define estado compartilhado (Id, Nome) e comportamento polimórfico (Coletar).
/// Não pode ser instanciada diretamente — só faz sentido como Satélite ou EstacaoClimatica.
/// </summary>
public abstract class FonteDeDados
{
    // Campo PRIVADO: encapsula o gerador aleatório usado na simulação dos dados.
    private readonly Random _rng;

    public string Id { get; }
    public string Nome { get; }
    public Coordenada Local { get; }

    protected FonteDeDados(string id, string nome, Coordenada local, int seed)
    {
        Id = id;
        Nome = nome;
        Local = local;
        _rng = new Random(seed);
    }

    /// <summary>Método protegido reutilizável pelas subclasses para gerar ruído realista.</summary>
    protected double Variar(double baseValor, double amplitude)
        => baseValor + (_rng.NextDouble() * 2 - 1) * amplitude;

    /// <summary>
    /// MÉTODO ABSTRATO (polimorfismo): cada fonte coleta uma medição de forma própria
    /// para a data informada. Implementado obrigatoriamente nas subclasses.
    /// </summary>
    public abstract Medicao Coletar(DateTime data);

    /// <summary>Validação comum a todas as fontes antes de aceitar uma medição.</summary>
    protected static Medicao Validar(string fonte, Medicao m, double min, double max)
    {
        if (m.Valor < min || m.Valor > max)
            throw new LeituraInvalidaException(fonte,
                $"valor {m.Valor:F2} {m.Unidade} fora da faixa esperada [{min}, {max}].");
        return m;
    }
}

/// <summary>
/// HERANÇA + POLIMORFISMO: satélite que entrega índice de vegetação (NDVI) entre -1 e 1.
/// NDVI alto indica vegetação densa e saudável — base do modelo de previsão de safra.
/// </summary>
public sealed class Satelite : FonteDeDados
{
    public string Constelacao { get; }

    public Satelite(string id, string nome, string constelacao, Coordenada local, int seed)
        : base(id, nome, local, seed)
    {
        Constelacao = constelacao;
    }

    public override Medicao Coletar(DateTime data)
    {
        // NDVI sazonal simulado: cresce ao longo do ciclo da cultura.
        double sazonal = 0.45 + 0.30 * Math.Sin((data.DayOfYear / 365.0) * Math.PI);
        double ndvi = Variar(sazonal, 0.08);
        return Validar(Nome, new Medicao(ndvi, "NDVI", data), -1.0, 1.0);
    }
}

/// <summary>
/// HERANÇA + POLIMORFISMO: estação climática que entrega precipitação acumulada (mm).
/// </summary>
public sealed class EstacaoClimatica : FonteDeDados
{
    public EstacaoClimatica(string id, string nome, Coordenada local, int seed)
        : base(id, nome, local, seed) { }

    public override Medicao Coletar(DateTime data)
    {
        // Chuva sazonal simulada (mm/dia), maior no verão do hemisfério sul.
        double sazonal = 4.0 + 3.5 * Math.Cos(((data.DayOfYear - 15) / 365.0) * 2 * Math.PI);
        double chuva = Math.Max(0, Variar(sazonal, 2.5));
        return Validar(Nome, new Medicao(chuva, "mm", data), 0.0, 200.0);
    }
}
