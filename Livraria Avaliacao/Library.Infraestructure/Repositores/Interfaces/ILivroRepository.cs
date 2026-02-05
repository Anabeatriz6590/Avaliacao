public interface ILivroRepository
{
    Task<IEnumerable<Livro>> ObterTodos();
    Task<Livro?> ObterPorId(int id);
    Task Adicionar(Livro livro);
}
