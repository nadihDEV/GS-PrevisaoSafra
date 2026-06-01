using PrevisaoSafra.Excecoes;

namespace PrevisaoSafra.Dominio;

/// <summary>
/// CLASSE PARTIAL (parte 2/2): métodos de cálculo e filtragem por data do Talhao.
/// </summary>
public partial class Talhao
{
    /// <summary>
    /// Filtra o histórico de NDVI por um intervalo de datas (uso preciso de DateTime).
    /// </summary>
    public IEnumerable<Medicao> NdviNoPeriodo(DateTime inicio, DateTime fim)
    {
        if (inicio > fim)
            throw new PeriodoInvalidoException(inicio, fim);

        return _historicoNdvi.Where(m => m.DataHora.Date >= inicio.Date
                                      && m.DataHora.Date <= fim.Date);
    }

    /// <summary>NDVI médio no período — indicador-chave de vigor da cultura.</summary>
    public double NdviMedio(DateTime inicio, DateTime fim)
    {
        var leituras = NdviNoPeriodo(inicio, fim).ToList();
        if (leituras.Count == 0)
            throw new DadosInsuficientesException(0, 1);

        return leituras.Average(m => m.Valor);
    }

    /// <summary>Precipitação acumulada (mm) no período.</summary>
    public double ChuvaAcumulada(DateTime inicio, DateTime fim)
    {
        if (inicio > fim)
            throw new PeriodoInvalidoException(inicio, fim);

        return _historicoChuva
            .Where(m => m.DataHora.Date >= inicio.Date && m.DataHora.Date <= fim.Date)
            .Sum(m => m.Valor);
    }
}
