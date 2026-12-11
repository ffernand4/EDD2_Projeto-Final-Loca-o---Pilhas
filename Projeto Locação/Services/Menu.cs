namespace ProjetoLocacao;

public class Menu
{
    private readonly EmpresaLocacao _empresa;
    public Menu(EmpresaLocacao empresa) => _empresa = empresa;

    public void Executar()
    {
        int opcao;
        do
        {
            Console.WriteLine("\n========== SISTEMA DE LOCAÇÃO ==========");
            Console.WriteLine("1 - Cadastrar tipo de equipamento");
            Console.WriteLine("2 - Consultar tipo de equipamento");
            Console.WriteLine("3 - Cadastrar equipamento");
            Console.WriteLine("4 - Registrar contrato de locação");
            Console.WriteLine("5 - Consultar contratos de locação");
            Console.WriteLine("6 - Liberar contrato de locação");
            Console.WriteLine("7 - Consultar contratos liberados");
            Console.WriteLine("8 - Devolver equipamentos");
            Console.WriteLine("0 - Sair");
            opcao = LerInt("Escolha: ");
            try
            {
                switch (opcao)
                {
                    case 1: CadastrarTipo(); break;
                    case 2: _empresa.ExibirTipos(); break;
                    case 3: CadastrarEquipamento(); break;
                    case 4: RegistrarContrato(); break;
                    case 5: _empresa.ExibirContratosAbertos(); break;
                    case 6: LiberarContrato(); break;
                    case 7: _empresa.ExibirContratosLiberados(); break;
                    case 8: DevolverEquipamentos(); break;
                    case 0: Console.WriteLine("Sistema encerrado."); break;
                    default: Console.WriteLine("Opção inválida."); break;
                }
            }
            catch (Exception ex) { Console.WriteLine($"Não foi possível concluir: {ex.Message}"); }
        } while (opcao != 0);
    }

    private void CadastrarTipo()
    {
        string id = LerTexto("Identificação do tipo: ");
        string descricao = LerTexto("Descrição: ");
        decimal diaria = LerDecimal("Valor da diária: ");
        _empresa.CadastrarTipo(id, descricao, diaria);
        Console.WriteLine("Tipo cadastrado com sucesso.");
    }

    private void CadastrarEquipamento()
    {
        string patrimonio = LerTexto("Número do patrimônio: ");
        string tipo = LerTexto("Identificação do tipo: ");
        bool avariado = LerSimNao("O equipamento está avariado? (S/N): ");
        _empresa.CadastrarEquipamento(patrimonio, tipo, avariado);
        Console.WriteLine("Equipamento cadastrado com sucesso.");
    }

    private void RegistrarContrato()
    {
        string nome = LerTexto("Nome do cliente: ");
        string documento = LerTexto("Documento do cliente: ");
        var cliente = new Cliente(documento, nome);
        DateTime saida = LerData("Data de saída (dd/mm/aaaa): ");
        DateTime retorno = LerData("Data de retorno (dd/mm/aaaa): ");
        var itens = new List<ItemContratado>();
        bool adicionar;
        do
        {
            Console.WriteLine("\nTipos cadastrados:");
            foreach (var tipo in _empresa.Tipos) Console.WriteLine(tipo);
            string id = LerTexto("Identificação do tipo desejado: ");
            var tipoEscolhido = _empresa.ObterTipo(id);
            int quantidade = LerInt("Quantidade: ");
            itens.Add(new ItemContratado(tipoEscolhido, quantidade));
            adicionar = LerSimNao("Adicionar outro tipo? (S/N): ");
        } while (adicionar);

        int numero = _empresa.RegistrarContrato(cliente, saida, retorno, itens);
        Console.WriteLine($"Contrato {numero} registrado com sucesso.");
    }

    private void LiberarContrato()
    {
        _empresa.ExibirContratosAbertos();
        int numero = LerInt("Número do contrato para liberar: ");
        _empresa.LiberarContrato(numero);
        Console.WriteLine("Contrato liberado. Equipamentos separados do estoque.");
    }

    private void DevolverEquipamentos()
    {
        _empresa.ExibirContratosLiberados();
        int numero = LerInt("Número do contrato: ");
        var contrato = _empresa.ObterContratoLiberado(numero);
        while (contrato.QuantidadePendente > 0)
        {
            var proximo = contrato.ProximoItemParaDevolucao()!;
            Console.WriteLine($"Próximo equipamento da pilha: {proximo.Patrimonio} ({proximo.Tipo.Descricao})");
            bool avariado = LerSimNao("Foi devolvido com avaria? (S/N): ");
            _empresa.DevolverProximoItem(numero, avariado);
            if (contrato.QuantidadePendente > 0)
                Console.WriteLine($"Devolução registrada. Restam {contrato.QuantidadePendente} equipamento(s).");
        }
        Console.WriteLine("Todos os equipamentos foram devolvidos. Contrato finalizado.");
    }

    private static string LerTexto(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? valor = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(valor)) return valor;
            Console.WriteLine("Campo obrigatório.");
        }
    }

    private static int LerInt(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            if (int.TryParse(Console.ReadLine(), out int valor))
            {
                if (mensagem.StartsWith("Escolha")) return valor;
                if (valor > 0) return valor;
            }
            Console.WriteLine(mensagem.StartsWith("Escolha") ? "Digite uma opção válida." : "Digite um número inteiro maior que zero.");
        }
    }

    private static decimal LerDecimal(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            if (decimal.TryParse(Console.ReadLine(), out decimal valor) && valor > 0) return valor;
            Console.WriteLine("Digite um valor maior que zero.");
        }
    }

    private static DateTime LerData(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            if (DateTime.TryParse(Console.ReadLine(), out DateTime data)) return data;
            Console.WriteLine("Data inválida.");
        }
    }

    private static bool LerSimNao(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string resposta = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (resposta == "S") return true;
            if (resposta == "N") return false;
            Console.WriteLine("Responda S ou N.");
        }
    }
}
