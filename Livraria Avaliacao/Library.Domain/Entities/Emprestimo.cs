public class Emprestimo
{
    public int Id { get; private set; }
    public int LivroId { get; private set; }
    public DateTime DataEmprestimo { get; private set; }
    public DateTime? DataDevolucao { get; private set; }
    public StatusEmprestimo Status { get; private set; }

    protected Emprestimo() { }

    public Emprestimo(int livroId)
    {
        LivroId = livroId;
        DataEmprestimo = DateTime.Now;
        Status = StatusEmprestimo.Ativo;
    }

    public void RegistrarDevolucao()
    {
        if (Status == StatusEmprestimo.Devolvido)
            throw new InvalidOperationException("O empréstimo já foi devolvido.");

        DataDevolucao = DateTime.Now;
        Status = StatusEmprestimo.Devolvido;
    }
}
