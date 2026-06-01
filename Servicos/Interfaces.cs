using PrevisaoSafra.Dominio;

namespace PrevisaoSafra.Servicos;

/// <summary>
/// INTERFACE: contrato de log. Permite injetar diferentes implementações
/// (console, arquivo, nula) sem acoplar o resto do sistema.
/// </summary>
public interface ILogger
{
    void Info(string mensagem);
    void Erro(string mensagem);
}

/// <summary>
/// INTERFACE GENÉRICA: repositório de leitura/escrita. Desacopla a fonte de
/// armazenamento (memória, arquivo, banco) das regras de negócio.
/// </summary>
public interface IRepositorio<T>
{
    void Adicionar(T item);
    IReadOnlyCollection<T> Listar();
}

/// <summary>
/// INTERFACE central de previsão. Cada modelo (NDVI, climático, combinado)
/// implementa este contrato — base do polimorfismo entre estratégias.
/// </summary>
public interface IPrevisorSafra
{
    string Nome { get; }
    PrevisaoResultado Prever(Talhao talhao, DateTime inicioCiclo, DateTime fimCiclo);
}
