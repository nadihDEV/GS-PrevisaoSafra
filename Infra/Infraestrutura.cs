using PrevisaoSafra.Dominio;
using PrevisaoSafra.Servicos;

namespace PrevisaoSafra.Infra;

/// <summary>Implementação de ILogger que escreve no console com cores.</summary>
public sealed class ConsoleLogger : ILogger
{
    public void Info(string mensagem)
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"[INFO  {DateTime.Now:HH:mm:ss}] {mensagem}");
        Console.ResetColor();
    }

    public void Erro(string mensagem)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERRO  {DateTime.Now:HH:mm:ss}] {mensagem}");
        Console.ResetColor();
    }
}

/// <summary>Repositório em memória de resultados de previsão.</summary>
public sealed class RepositorioPrevisoesMemoria : IRepositorio<PrevisaoResultado>
{
    private readonly List<PrevisaoResultado> _itens = new();

    public void Adicionar(PrevisaoResultado item) => _itens.Add(item);
    public IReadOnlyCollection<PrevisaoResultado> Listar() => _itens.AsReadOnly();
}

/// <summary>
/// Container de Injeção de Dependência simples (composition root manual).
/// Mantém o sistema desacoplado e testável sem depender de pacotes externos.
/// </summary>
public sealed class Container
{
    public ILogger Logger { get; }
    public IRepositorio<PrevisaoResultado> Repositorio { get; }
    public IReadOnlyList<IPrevisorSafra> Previsores { get; }

    public Container(
        ILogger logger,
        IRepositorio<PrevisaoResultado> repositorio,
        IReadOnlyList<IPrevisorSafra> previsores)
    {
        Logger = logger;
        Repositorio = repositorio;
        Previsores = previsores;
    }
}
