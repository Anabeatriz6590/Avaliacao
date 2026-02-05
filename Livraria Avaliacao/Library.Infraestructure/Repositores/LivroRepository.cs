public class LivroRepository : ILivroRepository
{
    private readonly LibraryContext _context;

    public LivroRepository(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Livro>> ObterTodos()
        => await _context.Livros.ToListAsync();

    public Task Adicionar(Livro livro)
    {
        _context.Livros.Add(livro);
        return Task.CompletedTask;
    }

    public async Task<Livro?> ObterPorId(int id)
    {
        return await _context.Livros.FindAsync(id);
    }
}
