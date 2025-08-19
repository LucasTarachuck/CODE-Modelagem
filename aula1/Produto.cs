public class Produto
{
    private int id { get; set; }
    private String nome { get; set; }
    private decimal preco { get; set; }
    private String descricao { get; set; }

    public Produto(int id, String nome, decimal preco, String descricao)
    {
        this.id = id;
        this.nome = nome;
        this.preco = preco;
        this.descricao = descricao;
    }

    public void exibirInfo()
    {
        Console.WriteLine($"{nome} - {descricao} - R${preco}");
    }
}