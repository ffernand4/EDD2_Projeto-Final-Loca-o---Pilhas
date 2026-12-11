namespace ProjetoLocacao;

public class ItemContratado
{
    public TipoEquipamento Tipo { get; }
    public int Quantidade { get; }

    public ItemContratado(TipoEquipamento tipo, int quantidade)
    {
        Tipo = tipo;
        Quantidade = quantidade;
    }
}
