namespace CatalogoFilmes.Domain.Exceptions;

/// <summary>Lançada quando uma regra de negócio do domínio é violada (HTTP 400).</summary>
public class ValidacaoDominioException(string mensagem) : Exception(mensagem);
