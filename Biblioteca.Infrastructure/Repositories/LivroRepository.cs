using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Domain.Repositories;

namespace Biblioteca.Infrastructure.Repositories;

public sealed class LivroRepository : ILivroRepository
{
    private readonly List<Livro> _livros = [];
    private readonly Lock _lock = new();
    private int _proximoId = 1;

    public IReadOnlyList<Livro> ListarTodos()
    {
        lock (_lock)
        {
            return _livros
                .OrderBy(l => l.Id)
                .Select(Clonar)
                .ToList();
        }
    }

    public Livro? ObterPorId(int id)
    {
        lock (_lock)
        {
            var livro = _livros.FirstOrDefault(l => l.Id == id);
            return livro is null ? null : Clonar(livro);
        }
    }

    public bool ExistePorTituloEAutor(string titulo, string autor, int? ignorarId = null)
    {
        lock (_lock)
        {
            return ExisteDuplicidadeSemLock(titulo, autor, ignorarId);
        }
    }

    public Livro Adicionar(Livro livro)
    {
        ArgumentNullException.ThrowIfNull(livro);

        lock (_lock)
        {
            if (ExisteDuplicidadeSemLock(livro.Titulo, livro.Autor, ignorarId: null))
            {
                throw new LivroDuplicadoException(livro.Titulo, livro.Autor);
            }

            var novoLivro = Livro.Reconstituir(
                _proximoId++,
                livro.Titulo,
                livro.Autor,
                livro.AnoPublicacao,
                livro.Disponivel);

            _livros.Add(novoLivro);
            return Clonar(novoLivro);
        }
    }

    public bool Atualizar(Livro livro)
    {
        ArgumentNullException.ThrowIfNull(livro);

        lock (_lock)
        {
            var indice = _livros.FindIndex(l => l.Id == livro.Id);
            if (indice < 0)
            {
                return false;
            }

            if (ExisteDuplicidadeSemLock(livro.Titulo, livro.Autor, ignorarId: livro.Id))
            {
                throw new LivroDuplicadoException(livro.Titulo, livro.Autor);
            }

            var idOriginal = _livros[indice].Id;
            _livros[indice] = Livro.Reconstituir(
                idOriginal,
                livro.Titulo,
                livro.Autor,
                livro.AnoPublicacao,
                livro.Disponivel);

            return true;
        }
    }

    public bool Remover(int id)
    {
        lock (_lock)
        {
            var indice = _livros.FindIndex(l => l.Id == id);
            if (indice < 0)
            {
                return false;
            }

            _livros.RemoveAt(indice);
            return true;
        }
    }

    private bool ExisteDuplicidadeSemLock(string titulo, string autor, int? ignorarId)
    {
        return _livros.Any(l =>
            (!ignorarId.HasValue || l.Id != ignorarId.Value)
            && l.PossuiMesmoTituloEAutor(titulo, autor));
    }

    private static Livro Clonar(Livro livro)
    {
        return Livro.Reconstituir(
            livro.Id,
            livro.Titulo,
            livro.Autor,
            livro.AnoPublicacao,
            livro.Disponivel);
    }
}
