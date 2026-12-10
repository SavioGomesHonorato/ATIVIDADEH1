namespace Biblioteca.Application.DTOs;

public sealed record CriarLivroRequest
{
    public string? Titulo { get; init; }
    public string? Autor { get; init; }
    public int AnoPublicacao { get; init; }
    public bool Disponivel { get; init; } = true;
}
