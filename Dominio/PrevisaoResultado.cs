namespace PrevisaoSafra.Dominio;

/// <summary>Resultado de uma previsão de safra para um talhão.</summary>
public sealed class PrevisaoResultado
{
    public string Talhao { get; init; } = "";
    public Cultura Cultura { get; init; }
    public string Modelo { get; init; } = "";
    public double ProdutividadeEstimadaTonHa { get; init; }
    public double ProducaoTotalTon { get; init; }
    public double ConfiancaPercentual { get; init; }
    public DateTime GeradoEm { get; init; }

    public override string ToString() =>
        $"[{Modelo}] {Talhao} ({Cultura}): "
      + $"{ProdutividadeEstimadaTonHa:F2} t/ha | total {ProducaoTotalTon:F1} t | "
      + $"confiança {ConfiancaPercentual:F0}%";
}

/// <summary>
/// CLASSE ESTÁTICA: utilitários agronômicos puros, sem estado. Centraliza constantes
/// de produtividade de referência e conversões usadas pelos modelos.
/// </summary>
public static class CalculadoraAgronomica
{
    /// <summary>Produtividade potencial de referência (t/ha) por cultura em condições ideais.</summary>
    public static double ProdutividadePotencial(Cultura cultura) => cultura switch
    {
        Cultura.Soja => 3.5,
        Cultura.Milho => 6.0,
        Cultura.Cafe => 2.0,
        Cultura.CanaDeAcucar => 80.0,
        _ => 1.0
    };

    /// <summary>Converte um NDVI médio em um fator de vigor entre 0 e 1.</summary>
    public static double FatorVigor(double ndviMedio)
        => Math.Clamp((ndviMedio - 0.1) / 0.8, 0.0, 1.0);

    /// <summary>Penaliza ou premia conforme a chuva acumulada x ideal da cultura.</summary>
    public static double FatorHidrico(double chuvaMm, double chuvaIdealMm)
    {
        if (chuvaIdealMm <= 0) return 1.0;
        double razao = chuvaMm / chuvaIdealMm;
        // Curva simples: penaliza seca e excesso, ótimo perto de 1.
        return Math.Clamp(1.0 - Math.Abs(1.0 - razao) * 0.6, 0.3, 1.0);
    }
}
