using CatalogoFilmes.Domain.Exceptions;

namespace CatalogoFilmes.Domain.Entities;

public class Filme
{
    public int Id { get; private set; }
    public string Titulo { get; private set; }
    public string Diretor { get; private set; }
    public int AnoLancamento { get; private set; }
    public bool Disponivel { get; private set; }

    public Filme(string? titulo, string? diretor, int anoLancamento, bool disponivel)
    {
        (Titulo, Diretor) = Validar(titulo, diretor, anoLancamento);
        AnoLancamento = anoLancamento;
        Disponivel = disponivel;
    }

    /// <summary>Define o identificador uma única vez (gerado pelo repositório).</summary>
    public void AtribuirId(int id)
    {
        if (Id != 0)
            throw new InvalidOperationException("O identificador do filme não pode ser alterado.");
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "O identificador deve ser maior que zero.");

        Id = id;
    }

    public void Atualizar(string? titulo, string? diretor, int anoLancamento, bool disponivel)
    {
        // Valida tudo antes de alterar qualquer campo, evitando estado parcial.
        var (tituloValido, diretorValido) = Validar(titulo, diretor, anoLancamento);

        Titulo = tituloValido;
        Diretor = diretorValido;
        AnoLancamento = anoLancamento;
        Disponivel = disponivel;
    }

    private static (string Titulo, string Diretor) Validar(string? titulo, string? diretor, int anoLancamento)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ValidacaoDominioException("O título é obrigatório e não pode conter apenas espaços.");

        if (string.IsNullOrWhiteSpace(diretor))
            throw new ValidacaoDominioException("O diretor é obrigatório e não pode conter apenas espaços.");

        var anoAtual = DateTime.Now.Year;
        if (anoLancamento <= 0 || anoLancamento > anoAtual)
            throw new ValidacaoDominioException($"O ano de lançamento deve ser maior que zero e não superior a {anoAtual}.");

        return (titulo.Trim(), diretor.Trim());
    }
}
