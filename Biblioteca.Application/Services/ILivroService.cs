using Biblioteca.Application.DTOs;

namespace Biblioteca.Application.Services;

public interface ILivroService
{
    IReadOnlyList<LivroResponse> ListarTodos();
    LivroResponse ObterPorId(int id);
    LivroResponse Criar(CriarLivroRequest request);
    void Atualizar(int id, AtualizarLivroRequest request);
    void Excluir(int id);
}
