using Biblioteca.Application.DTOs;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Domain.Repositories;

namespace Biblioteca.Application.Services;

public sealed class LivroService(ILivroRepository repository) : ILivroService
{
    private readonly ILivroRepository _repository = repository;

    public IReadOnlyList<LivroResponse> ListarTodos()
    {
        return _repository
            .ListarTodos()
            .Select(MapearParaResponse)
            .ToList();
    }

    public LivroResponse ObterPorId(int id)
    {
        var livro = _repository.ObterPorId(id)
            ?? throw new LivroNaoEncontradoException(id);

        return MapearParaResponse(livro);
    }

    public LivroResponse Criar(CriarLivroRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var anoAtual = DateTime.Now.Year;
        var novoLivro = Livro.Criar(
            request.Titulo,
            request.Autor,
            request.AnoPublicacao,
            request.Disponivel,
            anoAtual);

        if (_repository.ExistePorTituloEAutor(novoLivro.Titulo, novoLivro.Autor))
        {
            throw new LivroDuplicadoException(novoLivro.Titulo, novoLivro.Autor);
        }

        var livroSalvo = _repository.Adicionar(novoLivro);
        return MapearParaResponse(livroSalvo);
    }

    public void Atualizar(int id, AtualizarLivroRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var livro = _repository.ObterPorId(id)
            ?? throw new LivroNaoEncontradoException(id);

        var anoAtual = DateTime.Now.Year;
        livro.Atualizar(
            request.Titulo,
            request.Autor,
            request.AnoPublicacao,
            request.Disponivel,
            anoAtual);

        if (_repository.ExistePorTituloEAutor(livro.Titulo, livro.Autor, ignorarId: id))
        {
            throw new LivroDuplicadoException(livro.Titulo, livro.Autor);
        }

        if (!_repository.Atualizar(livro))
        {
            throw new LivroNaoEncontradoException(id);
        }
    }

    public void Excluir(int id)
    {
        if (!_repository.Remover(id))
        {
            throw new LivroNaoEncontradoException(id);
        }
    }

    private static LivroResponse MapearParaResponse(Livro livro)
    {
        return new LivroResponse(
            livro.Id,
            livro.Titulo,
            livro.Autor,
            livro.AnoPublicacao,
            livro.Disponivel);
    }
}
