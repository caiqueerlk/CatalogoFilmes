using CatalogoFilmes.Application.DTOs;

namespace CatalogoFilmes.Application.Services;

public interface IFilmeService
{
    IReadOnlyList<FilmeResponse> Listar();
    FilmeResponse ObterPorId(int id);
    FilmeResponse Cadastrar(FilmeRequest request);
    void Atualizar(int id, FilmeRequest request);
    void Excluir(int id);
}
