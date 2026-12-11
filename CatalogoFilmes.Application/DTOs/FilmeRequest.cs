namespace CatalogoFilmes.Application.DTOs;

/// <summary>Dados de entrada para cadastro e atualização (o Id nunca é recebido no corpo).</summary>
public record FilmeRequest(string? Titulo, string? Diretor, int AnoLancamento, bool Disponivel);
