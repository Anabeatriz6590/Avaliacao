public class Livro
{
    public int Id { get; private set; }
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public int QuantidadeDisponivel { get; private set; }

    protected Livro() { }

    public Livro(string titulo, string autor, int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("A quantidade inicial deve ser maior que zero!");

        Titulo = titulo;
        Autor = autor;
        QuantidadeDisponivel = quantidade;
    }

    public void Emprestar()
    {
        if (QuantidadeDisponivel <= 0) //Não permitir livro com quantidade ≤ 0, como foi pedido
            throw new InvalidOperationException(
                "Lamento, este livro está indisponível para empréstimo.");

        QuantidadeDisponivel--;
    }

    public void Devolver()
    {
        QuantidadeDisponivel++;
    }
}
