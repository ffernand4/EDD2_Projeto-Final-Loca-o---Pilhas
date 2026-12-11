namespace ProjetoLocacao;

public class TipoEquipamento
{
    public string Identificacao { get; }
    public string Descricao { get; }
    public decimal ValorDiaria { get; }
    public Queue<Equipamento> Disponiveis { get; } = new();

    public TipoEquipamento(string identificacao, string descricao, decimal valorDiaria)
    {
        Identificacao = identificacao;
        Descricao = descricao;
        ValorDiaria = valorDiaria;
    }

    public override string ToString() =>
        $"{Identificacao} - {Descricao} | Diária: {ValorDiaria:C}";
}
