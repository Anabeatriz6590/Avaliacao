public interface IEmprestimoRepository
{
    Task Adicionar(Emprestimo emprestimo);
    Task <IEnumerable<Emprestimo>> ObterPorPeriodo(DateTime inicio, DateTime fim);
}