using PrevisaoSafra.Dominio;
using PrevisaoSafra.Excecoes;

namespace PrevisaoSafra.Servicos;

/// <summary>
/// CLASSE ABSTRATA base dos previsores. Implementa a interface IPrevisorSafra e
/// concentra a validação mínima de dados; o cálculo específico fica nas subclasses
/// via método abstrato (Template Method + polimorfismo).
/// </summary>
public abstract class PrevisorBase : IPrevisorSafra
{
    protected const int MinimoLeituras = 3;

    public abstract string Nome { get; }

    public PrevisaoResultado Prever(Talhao talhao, DateTime inicioCiclo, DateTime fimCiclo)
    {
        if (inicioCiclo > fimCiclo)
            throw new PeriodoInvalidoException(inicioCiclo, fimCiclo);

        int disponiveis = talhao.NdviNoPeriodo(inicioCiclo, fimCiclo).Count();
        if (disponiveis < MinimoLeituras)
            throw new DadosInsuficientesException(disponiveis, MinimoLeituras);

        double prodHa = CalcularProdutividade(talhao, inicioCiclo, fimCiclo, out double confianca);

        return new PrevisaoResultado
        {
            Talhao = talhao.Nome,
            Cultura = talhao.Cultura,
            Modelo = Nome,
            ProdutividadeEstimadaTonHa = prodHa,
            ProducaoTotalTon = prodHa * talhao.AreaHectares,
            ConfiancaPercentual = confianca,
            GeradoEm = DateTime.Now
        };
    }

    /// <summary>Cada modelo calcula a produtividade (t/ha) à sua maneira.</summary>
    protected abstract double CalcularProdutividade(
        Talhao talhao, DateTime inicio, DateTime fim, out double confianca);
}

/// <summary>Modelo baseado apenas no NDVI orbital (vigor da vegetação).</summary>
public sealed class PrevisorNdvi : PrevisorBase
{
    public override string Nome => "Modelo-NDVI";

    protected override double CalcularProdutividade(
        Talhao talhao, DateTime inicio, DateTime fim, out double confianca)
    {
        double ndvi = talhao.NdviMedio(inicio, fim);
        double potencial = CalculadoraAgronomica.ProdutividadePotencial(talhao.Cultura);
        double vigor = CalculadoraAgronomica.FatorVigor(ndvi);
        confianca = 70 + vigor * 20;
        return potencial * vigor;
    }
}

/// <summary>
/// Modelo combinado: cruza NDVI orbital com clima histórico (precipitação),
/// que é exatamente a proposta da solução de previsão de safra.
/// </summary>
public sealed class PrevisorOrbitalClimatico : PrevisorBase
{
    public override string Nome => "Modelo-Orbital+Clima";

    protected override double CalcularProdutividade(
        Talhao talhao, DateTime inicio, DateTime fim, out double confianca)
    {
        double ndvi = talhao.NdviMedio(inicio, fim);
        double chuva = talhao.ChuvaAcumulada(inicio, fim);

        double potencial = CalculadoraAgronomica.ProdutividadePotencial(talhao.Cultura);
        double vigor = CalculadoraAgronomica.FatorVigor(ndvi);

        int dias = Math.Max(1, (fim.Date - inicio.Date).Days);
        double chuvaIdeal = dias * 4.5; // mm/dia de referência
        double hidrico = CalculadoraAgronomica.FatorHidrico(chuva, chuvaIdeal);

        confianca = 80 + (vigor * hidrico) * 15;
        return potencial * vigor * hidrico;
    }
}
