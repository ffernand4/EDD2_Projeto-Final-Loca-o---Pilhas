namespace ProjetoLocacao;

public class EmpresaLocacao
{
    private readonly Dictionary<string, TipoEquipamento> _tipos = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Equipamento> _equipamentos = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, ContratoLocacao> _contratosAbertos = new();
    private readonly Dictionary<int, ContratoLocacao> _contratosLiberados = new();
    private int _proximoNumeroContrato = 1;

    public IEnumerable<TipoEquipamento> Tipos => _tipos.Values;
    public IEnumerable<ContratoLocacao> ContratosAbertos => _contratosAbertos.Values;
    public IEnumerable<ContratoLocacao> ContratosLiberados => _contratosLiberados.Values;

    public void CadastrarTipo(string id, string descricao, decimal diaria)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Identificação e descrição são obrigatórias.");
        if (diaria <= 0) throw new ArgumentException("O valor da diária deve ser maior que zero.");
        if (_tipos.ContainsKey(id)) throw new InvalidOperationException("Já existe um tipo com essa identificação.");
        _tipos.Add(id, new TipoEquipamento(id, descricao, diaria));
    }

    public TipoEquipamento ObterTipo(string id) =>
        _tipos.TryGetValue(id, out var tipo) ? tipo :
        throw new InvalidOperationException("Tipo de equipamento não encontrado.");

    public void CadastrarEquipamento(string patrimonio, string idTipo, bool avariado)
    {
        if (string.IsNullOrWhiteSpace(patrimonio)) throw new ArgumentException("Patrimônio obrigatório.");
        if (_equipamentos.ContainsKey(patrimonio)) throw new InvalidOperationException("Patrimônio já cadastrado.");
        var tipo = ObterTipo(idTipo);
        var equipamento = new Equipamento(patrimonio, tipo, avariado);
        _equipamentos.Add(patrimonio, equipamento);
        if (!avariado) tipo.Disponiveis.Enqueue(equipamento);
    }

    public int RegistrarContrato(Cliente cliente, DateTime saida, DateTime retorno,
        List<ItemContratado> itens)
    {
        if (retorno.Date <= saida.Date) throw new ArgumentException("A data de retorno deve ser posterior à saída.");
        if (itens.Count == 0) throw new ArgumentException("Informe ao menos um tipo de equipamento.");
        if (itens.Any(i => i.Quantidade <= 0)) throw new ArgumentException("As quantidades devem ser maiores que zero.");
        if (itens.GroupBy(i => i.Tipo.Identificacao, StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1))
            throw new ArgumentException("Não repita o mesmo tipo no contrato.");

        int numero = _proximoNumeroContrato++;
        _contratosAbertos.Add(numero, new ContratoLocacao(numero, cliente, saida, retorno, itens));
        return numero;
    }

    public void LiberarContrato(int numero)
    {
        if (!_contratosAbertos.TryGetValue(numero, out var contrato))
            throw new InvalidOperationException("Contrato não encontrado entre os contratos aguardando liberação.");

        foreach (var item in contrato.ItensContratados)
        {
            if (item.Tipo.Disponiveis.Count < item.Quantidade)
                throw new InvalidOperationException($"Estoque insuficiente para {item.Tipo.Descricao}. Disponíveis: {item.Tipo.Disponiveis.Count}.");
        }

        foreach (var item in contrato.ItensContratados)
        {
            for (int i = 0; i < item.Quantidade; i++)
            {
                var equipamento = item.Tipo.Disponiveis.Dequeue();
                equipamento.LiberarParaLocacao();
                contrato.AdicionarItemLiberado(equipamento);
            }
        }

        _contratosAbertos.Remove(numero);
        _contratosLiberados.Add(numero, contrato);
    }

    public void DevolverProximoItem(int numero, bool avariado)
    {
        if (!_contratosLiberados.TryGetValue(numero, out var contrato))
            throw new InvalidOperationException("Contrato liberado não encontrado.");

        var equipamento = contrato.RegistrarDevolucao(avariado);
        if (!equipamento.Avariado)
            equipamento.Tipo.Disponiveis.Enqueue(equipamento);

        if (contrato.QuantidadePendente == 0)
        {
            Console.WriteLine($"Valor total da locação: {contrato.CalcularValor():C}");
            _contratosLiberados.Remove(numero);
        }
    }

    public ContratoLocacao ObterContratoLiberado(int numero) =>
        _contratosLiberados.TryGetValue(numero, out var contrato) ? contrato :
        throw new InvalidOperationException("Contrato liberado não encontrado.");

    public void ExibirTipos()
    {
        if (!_tipos.Any()) { Console.WriteLine("Nenhum tipo cadastrado."); return; }
        foreach (var tipo in _tipos.Values)
        {
            Console.WriteLine(tipo);
            var itens = _equipamentos.Values.Where(e => e.Tipo == tipo).ToList();
            if (itens.Count == 0) Console.WriteLine("  Nenhum item cadastrado.");
            foreach (var equipamento in itens)
            {
                string situacao = equipamento.Avariado ? "Avariado"
                    : equipamento.EmUso ? "Locado"
                    : "Disponível";
                Console.WriteLine($"  Patrimônio: {equipamento.Patrimonio} | {situacao}");
            }
        }
    }

    public void ExibirContratosAbertos()
    {
        if (!_contratosAbertos.Any()) { Console.WriteLine("Nenhum contrato aguardando liberação."); return; }
        foreach (var contrato in _contratosAbertos.Values) contrato.ExibirResumo();
    }

    public void ExibirContratosLiberados()
    {
        if (!_contratosLiberados.Any()) { Console.WriteLine("Nenhum contrato liberado."); return; }
        foreach (var contrato in _contratosLiberados.Values)
        {
            contrato.ExibirResumo();
            Console.WriteLine("Equipamentos ainda pendentes (próximo a devolver primeiro):");
            // Uma pilha é apresentada sem alterar sua ordem.
            foreach (var equipamento in contrato.ItensPendentesEmOrdem())
                Console.WriteLine($"  {equipamento.Patrimonio} - {equipamento.Tipo.Descricao}");
        }
    }
}
