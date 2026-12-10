namespace Biblioteca.Application.DTOs;

public sealed record LivroResponse(
    int Id,
    string Titulo,
    string Autor,
    int AnoPublicacao,
    bool Disponivel);
