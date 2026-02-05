public class EmprestimoRepository : IEmprestimoRepository
{
    private readonly LibraryContext _context;

    public EmprestimoRepository(LibraryContext context)
    {
        _context = context;
    }

    public Task Adicionar(Emprestimo emprestimo)
    {
        _context.Emprestimos.Add(emprestimo);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<Emprestimo>> ObterPorPeriodo(DateTime inicio, DateTime fim)
    {
        return await _context.Emprestimos
            .Where(e => e.DataEmprestimo >= inicio && e.DataEmprestimo <= fim)
            .ToListAsync();
    }
}
