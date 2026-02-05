[ApiController]
[Route("api/emprestimos")]
public class EmprestimosController : ControllerBase
{
    private readonly ILivroRepository _livroRepository;
    private readonly IEmprestimoRepository _emprestimoRepository;
    private readonly TransactionManager _transactionManager;

    public EmprestimosController(
        ILivroRepository livroRepository,
        IEmprestimoRepository emprestimoRepository,
        TransactionManager transactionManager)
    {
        _livroRepository = livroRepository;
        _emprestimoRepository = emprestimoRepository;
        _transactionManager = transactionManager;
    }

    [HttpPost("{livroId}")]
    public async Task<IActionResult> Post(int livroId)
    {
        var livro = await _livroRepository.ObterPorId(livroId);
        if (livro == null)
            return NotFound("Este livro não foi encontrado.");

        await _transactionManager.ExecuteAsync(async () =>
        {
            livro.Emprestar();

            var emprestimo = new Emprestimo
            {
                LivroId = livroId,
                DataEmprestimo = DateTime.Now,
                Status = StatusEmprestimo.Ativo
            };

            await _emprestimoRepository.Adicionar(emprestimo);
        });

        return Ok("Seu empréstimo foi realizado!");
    }
}
