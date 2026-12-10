using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Repositories;

public interface ILivroRepository
{
    IReadOnlyList<Livro> ListarTodos();
    Livro? ObterPorId(int id);
    bool ExistePorTituloEAutor(string titulo, string autor, int? ignorarId = null);
    Livro Adicionar(Livro livro);
    bool Atualizar(Livro livro);
    bool Remover(int id);
}
