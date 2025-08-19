public class Cliente
{
    private int id { get; set; }
    private String nome { get; set; }
    private String telefone{ get; set; }
    private String endereco { get; set; }

    public Cliente(int id, String nome, String telefone, String endereco)
    {
        this.id = id;
        this.nome = nome;
        this.telefone = telefone;
        this.endereco = endereco;
    }

    public void fazerPedido()
    {

    }

}