using PrevisaoSafra.Excecoes;

namespace PrevisaoSafra.Dominio;

/// <summary>
/// STRUCT: coordenada geográfica de um talhão. Tipo de valor leve e imutável,
/// adequado por representar um dado pequeno e sem identidade própria.
/// </summary>
public readonly struct Coordenada
{
    public double Latitude { get; }
    public double Longitude { get; }

    public Coordenada(double latitude, double longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new LeituraInvalidaException("Coordenada", $"latitude {latitude} fora de [-90, 90].");
        if (longitude < -180 || longitude > 180)
            throw new LeituraInvalidaException("Coordenada", $"longitude {longitude} fora de [-180, 180].");

        Latitude = latitude;
        Longitude = longitude;
    }

    public override string ToString() => $"({Latitude:F4}, {Longitude:F4})";
}

/// <summary>
/// STRUCT: medição instantânea coletada por uma fonte de dados em uma data.
/// Carrega o valor, a unidade e o instante da coleta para montagem do histórico.
/// </summary>
public readonly struct Medicao
{
    public double Valor { get; }
    public string Unidade { get; }
    public DateTime DataHora { get; }

    public Medicao(double valor, string unidade, DateTime dataHora)
    {
        Valor = valor;
        Unidade = unidade;
        DataHora = dataHora;
    }

    public override string ToString() => $"{DataHora:dd/MM/yyyy} - {Valor:F2} {Unidade}";
}
