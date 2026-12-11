using CatalogoFilmes.Domain.Entities;
using CatalogoFilmes.Domain.Interfaces;

namespace CatalogoFilmes.Infrastructure.Repositories;

/// <summary>
/// Repositório em memória. Deve ser registrado como Singleton para manter os dados
/// entre requisições. O lock protege contra acessos concorrentes.
/// </summary>
public class FilmeRepository : IFilmeRepository
{
    private readonly List<Filme> _filmes = [];
    private readonly Lock _lock = new();
    private int _proximoId = 1;

    public IReadOnlyList<Filme> ObterTodos()
    {
        lock (_lock)
            return _filmes.ToList();
    }

    public Filme? ObterPorId(int id)
    {
        lock (_lock)
            return _filmes.FirstOrDefault(f => f.Id == id);
    }

    public Filme Adicionar(Filme filme)
    {
        lock (_lock)
        {
            filme.AtribuirId(_proximoId++);
            _filmes.Add(filme);
            return filme;
        }
    }

    public bool Atualizar(Filme filme)
    {
        lock (_lock)
        {
            var indice = _filmes.FindIndex(f => f.Id == filme.Id);
            if (indice < 0)
                return false;

            _filmes[indice] = filme;
            return true;
        }
    }

    public bool Remover(int id)
    {
        lock (_lock)
            return _filmes.RemoveAll(f => f.Id == id) > 0;
    }

    public bool ExisteDuplicado(string titulo, string diretor, int? idIgnorado = null)
    {
        var t = titulo.Trim();
        var d = diretor.Trim();

        lock (_lock)
        {
            return _filmes.Any(f =>
                f.Id != idIgnorado &&
                f.Titulo.Equals(t, StringComparison.OrdinalIgnoreCase) &&
                f.Diretor.Equals(d, StringComparison.OrdinalIgnoreCase));
        }
    }
}
