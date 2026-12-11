namespace CatalogoFilmes.Application.Exceptions;

public class FilmeNaoEncontradoException(int id)
    : Exception($"Filme com id {id} não encontrado.");
