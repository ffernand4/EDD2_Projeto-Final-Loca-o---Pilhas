namespace ProjetoLocacao;

public class Cliente
{
    public string Documento { get; }
    public string Nome { get; }

    public Cliente(string documento, string nome)
    {
        Documento = documento;
        Nome = nome;
    }

    public override string ToString() => $"{Nome} (documento: {Documento})";
}
