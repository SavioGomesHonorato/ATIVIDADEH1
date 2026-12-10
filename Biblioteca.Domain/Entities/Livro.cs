using Biblioteca.Domain.Exceptions;

namespace Biblioteca.Domain.Entities;

public sealed class Livro
{
    public int Id { get; private set; }
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public int AnoPublicacao { get; private set; }
    public bool Disponivel { get; private set; }

    private Livro(int id, string titulo, string autor, int anoPublicacao, bool disponivel)
    {
        Id = id;
        Titulo = titulo;
        Autor = autor;
        AnoPublicacao = anoPublicacao;
        Disponivel = disponivel;
    }

    public static Livro Criar(string? titulo, string? autor, int anoPublicacao, bool disponivel, int anoAtual)
    {
        var (tituloNormalizado, autorNormalizado) = Validar(titulo, autor, anoPublicacao, anoAtual);
        return new Livro(0, tituloNormalizado, autorNormalizado, anoPublicacao, disponivel);
    }

    public static Livro Reconstituir(int id, string titulo, string autor, int anoPublicacao, bool disponivel)
    {
        if (id <= 0)
        {
            throw new DomainValidationException("O identificador do livro deve ser maior que zero.");
        }

        return new Livro(id, titulo, autor, anoPublicacao, disponivel);
    }

    public void Atualizar(string? titulo, string? autor, int anoPublicacao, bool disponivel, int anoAtual)
    {
        var (tituloNormalizado, autorNormalizado) = Validar(titulo, autor, anoPublicacao, anoAtual);

        Titulo = tituloNormalizado;
        Autor = autorNormalizado;
        AnoPublicacao = anoPublicacao;
        Disponivel = disponivel;
    }

    public bool PossuiMesmoTituloEAutor(string titulo, string autor)
    {
        return string.Equals(Titulo, titulo.Trim(), StringComparison.OrdinalIgnoreCase)
            && string.Equals(Autor, autor.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private static (string Titulo, string Autor) Validar(
        string? titulo,
        string? autor,
        int anoPublicacao,
        int anoAtual)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new DomainValidationException("O título do livro é obrigatório e não pode conter apenas espaços.");
        }

        if (string.IsNullOrWhiteSpace(autor))
        {
            throw new DomainValidationException("O autor do livro é obrigatório e não pode conter apenas espaços.");
        }

        if (anoPublicacao <= 0 || anoPublicacao > anoAtual)
        {
            throw new DomainValidationException(
                $"O ano de publicação deve ser maior que zero e não superior ao ano atual ({anoAtual}).");
        }

        return (titulo.Trim(), autor.Trim());
    }
}
