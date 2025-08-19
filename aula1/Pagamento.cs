using Microsoft.VisualBasic;

public class Pagamento
{
    private int pagamentoId { get; set; }
    private String tipo { get; set; }
    private decimal valor { get; set; }
    private String status { get; set; }

    public Pagamento(int pagamentoId, String tipo, decimal valor, String status)
    {
        this.pagamentoId = pagamentoId;
        this.tipo = tipo;
        this.valor = valor;
        this.status = status;
    }

    public void Processar()
    {
        status = "pago";
        Console.WriteLine($"Pagamento de valor R${valor} via tipo {tipo} processado");
    }
}