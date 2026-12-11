using CatalogoFilmes.Application.DTOs;
using CatalogoFilmes.Application.Exceptions;
using CatalogoFilmes.Domain.Entities;
using CatalogoFilmes.Domain.Interfaces;

namespace CatalogoFilmes.Application.Services;

public class FilmeService(IFilmeRepository repositorio) : IFilmeService
{
    public IReadOnlyList<FilmeResponse> Listar() =>
        repositorio.ObterTodos().Select(ParaResponse).ToList();

    public FilmeResponse ObterPorId(int id)
    {
        var filme = repositorio.ObterPorId(id) ?? throw new FilmeNaoEncontradoException(id);
        return ParaResponse(filme);
    }

    public FilmeResponse Cadastrar(FilmeRequest request)
    {
        // O construtor da entidade valida os dados (400).
        var filme = new Filme(request.Titulo, request.Diretor, request.AnoLancamento, request.Disponivel);

        if (repositorio.ExisteDuplicado(filme.Titulo, filme.Diretor))
            throw new FilmeDuplicadoException(filme.Titulo, filme.Diretor);

        var criado = repositorio.Adicionar(filme);
        return ParaResponse(criado);
    }

    public void Atualizar(int id, FilmeRequest request)
    {
        var filme = repositorio.ObterPorId(id) ?? throw new FilmeNaoEncontradoException(id);

        // Valida os novos dados sem alterar o filme existente.
        var candidato = new Filme(request.Titulo, request.Diretor, request.AnoLancamento, request.Disponivel);

        // Duplicidade considera outros filmes (o próprio filme é ignorado).
        if (repositorio.ExisteDuplicado(candidato.Titulo, candidato.Diretor, id))
            throw new FilmeDuplicadoException(candidato.Titulo, candidato.Diretor);

        filme.Atualizar(request.Titulo, request.Diretor, request.AnoLancamento, request.Disponivel);

        if (!repositorio.Atualizar(filme))
            throw new FilmeNaoEncontradoException(id);
    }

    public void Excluir(int id)
    {
        if (!repositorio.Remover(id))
            throw new FilmeNaoEncontradoException(id);
    }

    private static FilmeResponse ParaResponse(Filme f) =>
        new(f.Id, f.Titulo, f.Diretor, f.AnoLancamento, f.Disponivel);
}
