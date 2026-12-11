namespace CatalogoFilmes.Application.DTOs;

public record FilmeResponse(int Id, string Titulo, string Diretor, int AnoLancamento, bool Disponivel);
