public class Estoque
{
    private Dictionary<Produto, int> produtos { get; set; }

    public Estoque(Dictionary<Produto, int> produtosIniciais)
    {
        produtos = new Dictionary<Produto, int>(produtosIniciais);
    }
}