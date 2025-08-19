public class Gerente
{
    private int id { get; set; }
    private String nome { get; set; }

    public Gerente(int id, String nome)
    {
        this.id = id;
        this.nome = nome;
    }

    public void resgistrarPedido(Pedido pedido, List<Produto> produtos)
    {
        foreach (var produto in produtos)
        {
            pedido.adicionarProduto(produto);
        }
        pedido.atualizarStatus("Registrado");
    }
}