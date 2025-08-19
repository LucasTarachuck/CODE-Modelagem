public class Pedido
{
    private int pedidoId { get; set; }
    private Cliente cliente { get; set; }
    private List<Produto> produtos { get; set; } = new List<Produto>();
    private String status { get; set; }
    private DateTime dataHora { get; set; }
    private decimal valorTotal { get; set; }

    public Pedido(int pedidoId, Cliente cliente, List<Produto> produtos, String status, DateTime dataHora, decimal valorTotal)
    {
        this.pedidoId = pedidoId;
        this.cliente = cliente;
        this.produtos = produtos;
        this.status = status;
        this.dataHora = dataHora;
        this.valorTotal = valorTotal;
    }
}