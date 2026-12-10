namespace Biblioteca.Domain.Exceptions;

public sealed class LivroDuplicadoException(string titulo, string autor)
    : Exception($"Já existe um livro cadastrado com o título '{titulo}' e autor '{autor}'.")
{
    public string Titulo { get; } = titulo;
    public string Autor { get; } = autor;
}
