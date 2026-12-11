namespace ProjetoLocacao;

public static class ContratoLocacaoExtensions
{
    public static IEnumerable<Equipamento> ItensPendentesEmOrdem(this ContratoLocacao contrato)
    {
        // A consulta usa uma cópia da pilha para não modificar o contrato.
        return contrato.CopiarPilhaParaConsulta();
    }
}
