using CatalogoFilmes.Domain.Entities;

namespace CatalogoFilmes.Domain.Interfaces;

public interface IFilmeRepository
{
    IReadOnlyList<Filme> ObterTodos();
    Filme? ObterPorId(int id);

  
    Filme Adicionar(Filme filme);

    bool Atualizar(Filme filme);

   
    bool Remover(int id);

    /// <summary>Verifica duplicidade de título + diretor, ignorando maiúsculas/minúsculas.</summary>
    /// <param name="idIgnorado">Id do filme que está sendo atualizado (não conta como duplicado de si mesmo).</param>
    bool ExisteDuplicado(string titulo, string diretor, int? idIgnorado = null);
}
