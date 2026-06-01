using PrevisaoSafra.Dominio;
using PrevisaoSafra.Excecoes;
using PrevisaoSafra.Infra;
using PrevisaoSafra.Servicos;

namespace PrevisaoSafra;

/// <summary>
/// Ponto de entrada. Monta as dependências (DI manual), simula a coleta de dados
/// orbitais + clima e roda os modelos de previsão de safra sobre cada talhão.
/// </summary>
public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ---- Composition Root: injeção de dependências ----
        ILogger logger = new ConsoleLogger();
        IRepositorio<PrevisaoResultado> repo = new RepositorioPrevisoesMemoria();
        IReadOnlyList<IPrevisorSafra> previsores = new IPrevisorSafra[]
        {
            new PrevisorNdvi(),
            new PrevisorOrbitalClimatico()
        };
        var container = new Container(logger, repo, previsores);
        var coleta = new ColetaService(logger);

        Cabecalho();

        // ---- Cenário simulado: ciclo de safra de soja e café ----
        DateTime inicioCiclo = new(2025, 10, 1);
        DateTime fimCiclo = new(2026, 1, 31);

        var talhoes = new List<(Talhao talhao, Satelite sat, EstacaoClimatica est)>
        {
            CriarMonitoramento("Fazenda Boa Vista - Gleba A", Cultura.Soja, 120.0,
                               new Coordenada(-21.17, -47.81), seed: 1),
            CriarMonitoramento("Sítio Aurora - Talhão 3", Cultura.Cafe, 35.0,
                               new Coordenada(-21.78, -46.57), seed: 2),
            CriarMonitoramento("Agro Horizonte - Pivô Central", Cultura.Milho, 200.0,
                               new Coordenada(-18.92, -48.27), seed: 3),
        };

        foreach (var (talhao, sat, est) in talhoes)
        {
            // TRATAMENTO DE EXCEÇÕES: erros de um talhão não derrubam o sistema.
            try
            {
                logger.Info($"Processando '{talhao.Nome}' ({talhao.Cultura}, "
                          + $"{talhao.AreaHectares:F0} ha)...");

                coleta.ColetarPeriodo(talhao, sat, est, inicioCiclo, fimCiclo);

                foreach (var previsor in container.Previsores)
                {
                    PrevisaoResultado r = previsor.Prever(talhao, inicioCiclo, fimCiclo);
                    container.Repositorio.Adicionar(r);
                    Console.WriteLine("   -> " + r);
                }
            }
            catch (DadosInsuficientesException ex)
            {
                logger.Erro($"'{talhao.Nome}': {ex.Message}");
            }
            catch (LeituraInvalidaException ex)
            {
                logger.Erro($"'{talhao.Nome}': {ex.Message}");
            }
            catch (PrevisaoSafraException ex)
            {
                logger.Erro($"'{talhao.Nome}': erro de domínio - {ex.Message}");
            }

            Console.WriteLine();
        }

        DemonstrarTratamentoDeErro(logger, previsores[0]);
        Resumo(container.Repositorio);
    }

    /// <summary>Monta o trio (talhão, satélite, estação) para um monitoramento.</summary>
    private static (Talhao, Satelite, EstacaoClimatica) CriarMonitoramento(
        string nome, Cultura cultura, double area, Coordenada local, int seed)
    {
        var talhao = new Talhao(nome, cultura, area, local);
        var satelite = new Satelite($"SAT-{seed:00}", "Sentinel-2", "Copernicus", local, seed);
        var estacao = new EstacaoClimatica($"EST-{seed:00}", "Estação INMET", local, seed + 100);
        return (talhao, satelite, estacao);
    }

    /// <summary>Mostra explicitamente que o sistema captura erros sem quebrar.</summary>
    private static void DemonstrarTratamentoDeErro(ILogger logger, IPrevisorSafra previsor)
    {
        Console.WriteLine("--- Demonstração de robustez (tratamento de exceções) ---");
        var talhaoVazio = new Talhao("Talhão sem dados", Cultura.CanaDeAcucar, 10,
                                     new Coordenada(-20.0, -47.0));
        try
        {
            previsor.Prever(talhaoVazio, new DateTime(2025, 10, 1), new DateTime(2026, 1, 31));
        }
        catch (DadosInsuficientesException ex)
        {
            logger.Erro($"Capturado com segurança: {ex.Message}");
        }
        Console.WriteLine();
    }

    private static void Cabecalho()
    {
        Console.WriteLine("============================================================");
        Console.WriteLine("   PREVISÃO DE SAFRA - Dados Orbitais + Clima Histórico");
        Console.WriteLine("   Global Solution | Indústria Espacial");
        Console.WriteLine($"   Execução: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
        Console.WriteLine("============================================================\n");
    }

    private static void Resumo(IRepositorio<PrevisaoResultado> repo)
    {
        var itens = repo.Listar();
        Console.WriteLine("================== RESUMO DAS PREVISÕES ====================");
        Console.WriteLine($"Total de previsões geradas: {itens.Count}");

        double producaoTotal = itens.Sum(p => p.ProducaoTotalTon);
        Console.WriteLine($"Produção total estimada (todos os modelos): {producaoTotal:F1} t");

        var melhor = itens.OrderByDescending(p => p.ConfiancaPercentual).FirstOrDefault();
        if (melhor is not null)
            Console.WriteLine($"Previsão de maior confiança: {melhor}");
        Console.WriteLine("===========================================================");
    }
}
