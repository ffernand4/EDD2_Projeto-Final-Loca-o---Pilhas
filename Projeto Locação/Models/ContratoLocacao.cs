namespace ProjetoLocacao;

public partial class ContratoLocacao
{
    private readonly Stack<Equipamento> _itensLiberados = new();
    private readonly List<Equipamento> _itensDevolvidos = new();

    public int Numero { get; }
    public Cliente Cliente { get; }
    public DateTime DataSaida { get; }
    public DateTime DataRetorno { get; }
    public List<ItemContratado> ItensContratados { get; }
    public IReadOnlyCollection<Equipamento> ItensDevolvidos => _itensDevolvidos.AsReadOnly();
    public int QuantidadePendente => _itensLiberados.Count;

    public ContratoLocacao(int numero, Cliente cliente, DateTime dataSaida,
        DateTime dataRetorno, List<ItemContratado> itens)
    {
        Numero = numero;
        Cliente = cliente;
        DataSaida = dataSaida;
        DataRetorno = dataRetorno;
        ItensContratados = itens;
    }

    public void AdicionarItemLiberado(Equipamento equipamento) => _itensLiberados.Push(equipamento);

    public Equipamento? ProximoItemParaDevolucao() =>
        _itensLiberados.Count > 0 ? _itensLiberados.Peek() : null;

    public Equipamento RegistrarDevolucao(bool avariado)
    {
        if (_itensLiberados.Count == 0)
            throw new InvalidOperationException("Não há equipamentos pendentes de devolução.");

        var equipamento = _itensLiberados.Pop();
        equipamento.RegistrarDevolucao(avariado);
        _itensDevolvidos.Add(equipamento);
        return equipamento;
    }

    public decimal CalcularValor()
    {
        int dias = Math.Max(1, (DataRetorno.Date - DataSaida.Date).Days);
        return ItensContratados.Sum(item => item.Tipo.ValorDiaria * item.Quantidade * dias);
    }

    public void ExibirResumo()
    {
        Console.WriteLine($"Contrato: {Numero} | Cliente: {Cliente}");
        Console.WriteLine($"Saída: {DataSaida:dd/MM/yyyy} | Retorno: {DataRetorno:dd/MM/yyyy}");
        foreach (var item in ItensContratados)
            Console.WriteLine($"  {item.Tipo.Descricao} - {item.Quantidade} unidade(s) - {item.Tipo.ValorDiaria:C}/dia");
    }
}
