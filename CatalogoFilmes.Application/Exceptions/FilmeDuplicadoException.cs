namespace CatalogoFilmes.Application.Exceptions;


public class FilmeDuplicadoException(string titulo, string diretor)
    : Exception($"Já existe um filme com o título '{titulo}' e o diretor '{diretor}'.");
