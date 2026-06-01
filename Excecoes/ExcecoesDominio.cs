namespace PrevisaoSafra.Excecoes;

/// <summary>
/// Exceção base do domínio. Todas as exceções específicas do sistema herdam dela,
/// permitindo capturar erros de negócio de forma centralizada sem mascarar erros
/// inesperados do runtime.
/// </summary>
public abstract class PrevisaoSafraException : Exception
{
    protected PrevisaoSafraException(string mensagem) : base(mensagem) { }
    protected PrevisaoSafraException(string mensagem, Exception inner) : base(mensagem, inner) { }
}

/// <summary>Lançada quando uma leitura de satélite/clima está fora de faixas físicas válidas.</summary>
public sealed class LeituraInvalidaException : PrevisaoSafraException
{
    public string Fonte { get; }

    public LeituraInvalidaException(string fonte, string mensagem)
        : base($"Leitura inválida da fonte '{fonte}': {mensagem}")
    {
        Fonte = fonte;
    }
}

/// <summary>Lançada quando não há dados orbitais suficientes para gerar uma previsão confiável.</summary>
public sealed class DadosInsuficientesException : PrevisaoSafraException
{
    public int QuantidadeDisponivel { get; }
    public int QuantidadeMinima { get; }

    public DadosInsuficientesException(int disponivel, int minima)
        : base($"Dados insuficientes para previsão: {disponivel} leitura(s) disponível(is), "
             + $"mínimo exigido é {minima}.")
    {
        QuantidadeDisponivel = disponivel;
        QuantidadeMinima = minima;
    }
}

/// <summary>Lançada quando um intervalo de datas do histórico é inconsistente.</summary>
public sealed class PeriodoInvalidoException : PrevisaoSafraException
{
    public PeriodoInvalidoException(DateTime inicio, DateTime fim)
        : base($"Período inválido: início {inicio:dd/MM/yyyy} é posterior ao fim {fim:dd/MM/yyyy}.") { }
}
