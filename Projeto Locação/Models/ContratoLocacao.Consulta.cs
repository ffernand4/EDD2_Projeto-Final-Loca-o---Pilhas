namespace ProjetoLocacao;

public partial class ContratoLocacao
{
    public IEnumerable<Equipamento> CopiarPilhaParaConsulta()
    {
        return _itensLiberados.ToArray();
    }
}
