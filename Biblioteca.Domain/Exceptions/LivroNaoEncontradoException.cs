namespace Biblioteca.Domain.Exceptions;

public sealed class LivroNaoEncontradoException(int id)
    : Exception($"Livro com identificador {id} não foi encontrado.")
{
    public int LivroId { get; } = id;
}
