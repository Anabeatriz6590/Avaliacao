[ApiController]
[Route("api/relatorios")]
public class RelatoriosController : ControllerBase
{
    private readonly LibraryContext _context;

    public RelatoriosController(LibraryContext context)
    {
        _context = context;
    }

    [HttpGet("baixo-estoque")]
    public async Task<IActionResult> BaixoEstoque()
    {
        var livros = await _context.Livros
            .AsNoTracking()
            .Where(l => l.QuantidadeDisponivel < 3)
            .ToListAsync();

        return Ok(livros);
    }

    [HttpGet("emprestimos-periodo")]
    public async Task<IActionResult> EmprestimosPorPeriodo(DateTime inicio, DateTime fim)
    {
        var emprestimos = await _context.Emprestimos
            .Where(e => e.DataEmprestimo >= inicio && e.DataEmprestimo <= fim)
            .ToListAsync();

        return Ok(emprestimos);
    }

    [HttpGet("acervo-geral")]
    public async Task<IActionResult> AcervoGeral()
    {
        var relatorio = new
        {
            TotalLivros = await _context.Livros.CountAsync(),
            Indisponiveis = await _context.Livros
                .Where(l => l.QuantidadeDisponivel == 0)
                .ToListAsync()
        };

        return Ok(relatorio);
    }
}
