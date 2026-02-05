[ApiController]
[Route("api/livros")]
public class LivrosController : ControllerBase
{
    private readonly ILivroRepository _repository;

    public LivrosController(ILivroRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var livros = await _repository.ObterTodos();
        return Ok(livros);
    }

    [HttpPost]
    public async Task<IActionResult> Post(Livro livro)
    {
        if (livro.QuantidadeDisponivel <= 0)
            return BadRequest("A quantidade inicial deve ser maior que zero.");

        await _repository.Adicionar(livro);
        return Created("", livro);
    }
}
