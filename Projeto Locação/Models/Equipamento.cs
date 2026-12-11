namespace ProjetoLocacao;

public class Equipamento
{
    public string Patrimonio { get; }
    public TipoEquipamento Tipo { get; }
    public bool Avariado { get; private set; }
    public bool EmUso { get; private set; }

    public Equipamento(string patrimonio, TipoEquipamento tipo, bool avariado)
    {
        Patrimonio = patrimonio;
        Tipo = tipo;
        Avariado = avariado;
    }

    public void LiberarParaLocacao()
    {
        if (Avariado || EmUso)
            throw new InvalidOperationException("Equipamento indisponível.");
        EmUso = true;
    }

    public void RegistrarDevolucao(bool apresentouAvaria)
    {
        EmUso = false;
        if (apresentouAvaria)
            Avariado = true;
    }

    public override string ToString() =>
        $"{Patrimonio} | {Tipo.Descricao} | {(Avariado ? "Avariado" : "Em condições")} | {(EmUso ? "Em uso" : "Fora de uso")}";
}
