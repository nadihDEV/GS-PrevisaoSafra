using PrevisaoSafra.Dominio;

namespace PrevisaoSafra.Servicos;

/// <summary>
/// Orquestra a coleta diária das fontes (satélite + estação) e popula o histórico
/// do talhão. Demonstra manipulação precisa de DateTime ao varrer o ciclo dia a dia.
/// </summary>
public sealed class ColetaService
{
    private readonly ILogger _logger;

    public ColetaService(ILogger logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Coleta uma medição por dia entre início e fim para cada fonte, registrando no talhão.
    /// </summary>
    public void ColetarPeriodo(
        Talhao talhao, Satelite satelite, EstacaoClimatica estacao,
        DateTime inicio, DateTime fim)
    {
        int dias = 0;
        for (DateTime dia = inicio.Date; dia <= fim.Date; dia = dia.AddDays(1))
        {
            talhao.RegistrarNdvi(satelite.Coletar(dia));
            talhao.RegistrarChuva(estacao.Coletar(dia));
            dias++;
        }

        _logger.Info($"Coleta concluída para '{talhao.Nome}': {dias} dia(s), "
                   + $"{talhao.HistoricoNdvi.Count} leitura(s) NDVI e "
                   + $"{talhao.HistoricoChuva.Count} de chuva.");
    }
}
