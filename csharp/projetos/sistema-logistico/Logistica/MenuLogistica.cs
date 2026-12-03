using System;

class MenuLogistica
{
    private CatalogoProdutos catalogo;
    private FilaDespacho fila;
    private RotaEntrega[] rotas;
    private int quantidadeRotas;
    private int proximoId;

    public MenuLogistica(CatalogoProdutos catalogo)
    {
        this.catalogo = catalogo;
        fila = new FilaDespacho();
        rotas = new RotaEntrega[4];
        proximoId = 1;
    }

    public void Executar()
    {
        while (true)
        {
            string opcao = LerOpcao("\n1 - Gerenciar estoque\n2 - Criar pedido\n3 - Processar fila de despacho" +
                "\n4 - Montar e navegar rotas\n5 - Consultar histórico e retornar\n0 - Sair");
            if (opcao == null || opcao == "0")
            {
                return;
            }

            try
            {
                switch (opcao)
                {
                    case "1": MenuEstoque(); break;
                    case "2": CriarPedido(); break;
                    case "3": MenuDespacho(); break;
                    case "4": MenuRotas(); break;
                    case "5": MenuHistorico(); break;
                    default: Console.WriteLine("Opção inválida."); break;
                }
            }
            catch (Exception erro)
            {
                Console.WriteLine(erro.Message);
            }
        }
    }

    private void MenuEstoque()
    {
        while (true)
        {
            string opcao = LerOpcao("\n1 - Listar produtos\n2 - Buscar por SKU\n3 - Buscar por categoria" +
                "\n4 - Alterar estoque\n5 - Cadastrar produto\n0 - Voltar");
            if (opcao == null || opcao == "0")
            {
                return;
            }

            try
            {
                switch (opcao)
                {
                    case "1": MostrarProdutos(catalogo.ListarProdutos()); break;
                    case "2": MostrarProduto(BuscarProduto(LerTexto("SKU: "))); break;
                    case "3": MostrarProdutos(catalogo.BuscarPorCategoria(LerTexto("Categoria: "))); break;
                    case "4":
                        Produto produto = BuscarProduto(LerTexto("SKU: "));
                        int variacao = LerInteiro("Variação (positiva para abastecer): ");
                        int saldo = catalogo.AlterarEstoque(produto.Sku, variacao);
                        Console.WriteLine("Estoque atual: " + saldo);
                        break;
                    case "5": CadastrarProduto(); break;
                    default: Console.WriteLine("Opção inválida."); break;
                }
            }
            catch (Exception erro)
            {
                Console.WriteLine(erro.Message);
            }
        }
    }

    private void CadastrarProduto()
    {
        string sku = LerTexto("SKU: ");
        string nome = LerTexto("Nome: ");
        string categoria = LerTexto("Categoria: ");
        if (sku == "0" || sku.Contains(';') || nome.Contains(';') || categoria.Contains(';'))
        {
            throw new ArgumentException("Use um SKU diferente de 0 e não use ponto e vírgula no cadastro.");
        }

        decimal preco = CatalogoProdutos.ConverterPreco(LerTexto("Preço: "));
        int peso = LerInteiro("Peso em gramas: ");
        int estoque = LerInteiro("Estoque inicial: ");
        catalogo.CadastrarProduto(new Produto(sku, nome, categoria, preco, peso, estoque));
        Console.WriteLine("Produto cadastrado.");
    }

    private void MostrarProdutos(Produto[] produtos)
    {
        int criterio = LerInteiro("Ordem (0 - atual, 1 - nome, 2 - peso, 3 - preço): ");
        if (criterio != 0)
        {
            produtos = catalogo.OrdenarProdutos(produtos, criterio);
        }
        for (int i = 0; i < produtos.Length; i++)
        {
            MostrarProduto(produtos[i]);
        }
    }

    private static void MostrarProduto(Produto produto)
    {
        Console.WriteLine(produto.Sku + " | " + produto.Nome + " | " + produto.Categoria +
            " | " + produto.PesoGramas + " g | R$ " + produto.Preco.ToString("F2") +
            " | Estoque: " + produto.Estoque);
    }

    private Produto BuscarProduto(string sku)
    {
        Produto produto = catalogo.BuscarPorSKU(sku);
        if (produto == null)
        {
            throw new ArgumentException("Produto não encontrado.");
        }
        return produto;
    }

    private void CriarPedido()
    {
        string cliente = LerTexto("Cliente: ");
        string endereco = LerTexto("Endereço: ");
        Pedido pedido = new Pedido(proximoId, cliente, endereco);

        while (true)
        {
            Console.Write("SKU (Enter para fechar ou 0 para cancelar): ");
            string sku = Console.ReadLine();
            if (sku != null)
            {
                sku = sku.Trim();
            }
            if (sku == null || sku == "0")
            {
                Console.WriteLine("Pedido não fechado. Estoque inalterado.");
                return;
            }
            if (sku == "")
            {
                break;
            }

            try
            {
                Produto produto = BuscarProduto(sku);
                Console.WriteLine(produto.Nome + " | Estoque: " + produto.Estoque);
                pedido.AdicionarItem(produto, LerInteiro("Quantidade: "));
                Console.WriteLine("Item incluído.");
            }
            catch (Exception erro)
            {
                Console.WriteLine(erro.Message);
            }
        }

        if (pedido.QuantidadeItens == 0)
        {
            Console.WriteLine("Pedido não fechado: nenhum item foi incluído.");
            return;
        }

        MostrarPedido(pedido, true);
        Console.Write("Fechar e enfileirar? (S/N): ");
        string confirmacao = Console.ReadLine();
        if (confirmacao != null)
        {
            confirmacao = confirmacao.Trim();
        }
        if (confirmacao != "S" && confirmacao != "s")
        {
            Console.WriteLine("Pedido não fechado. Estoque inalterado.");
            return;
        }

        catalogo.BaixarEstoque(pedido);
        fila.Enfileirar(pedido);
        proximoId++;
        Log.Registrar("Pedido " + pedido.Id + " enfileirado para " + pedido.Cliente + ".");
        Console.WriteLine("Pedido " + pedido.Id + " enfileirado.");
    }

    private void MenuDespacho()
    {
        Pedido pedido = fila.ConsultarPrimeiro();
        if (pedido == null)
        {
            Console.WriteLine("Fila de despacho vazia.");
            return;
        }

        Console.WriteLine("Próximo pedido da fila:");
        MostrarPedido(pedido, false);
        RotaEntrega rota = SelecionarRota();
        if (rota != null)
        {
            Despachar(rota);
        }
    }

    private void Despachar(RotaEntrega rota)
    {
        Pedido pedido = fila.Desenfileirar();
        if (pedido == null)
        {
            Console.WriteLine("Fila de despacho vazia.");
            return;
        }

        rota.Inserir(pedido);
        Log.Registrar("Pedido " + pedido.Id + " despachado para " + rota.Entregador + ".");
        Console.WriteLine("Pedido " + pedido.Id + " despachado para " + rota.Entregador + ".");
    }

    private void MenuRotas()
    {
        string opcao = LerOpcao("1 - Criar rota\n2 - Abrir rota\n0 - Voltar");
        RotaEntrega rota = null;
        if (opcao == "1")
        {
            rota = CriarRota();
        }
        else if (opcao == "2")
        {
            rota = SelecionarRota();
        }
        else if (opcao != null && opcao != "0")
        {
            Console.WriteLine("Opção inválida.");
        }

        if (rota != null)
        {
            OperarRota(rota);
        }
    }

    private RotaEntrega CriarRota()
    {
        string nome = LerTexto("Entregador: ");
        for (int i = 0; i < quantidadeRotas; i++)
        {
            if (rotas[i].Entregador.ToLower() == nome.ToLower())
            {
                throw new ArgumentException("Esse entregador já tem uma rota.");
            }
        }

        if (quantidadeRotas == rotas.Length)
        {
            RotaEntrega[] novo = new RotaEntrega[rotas.Length * 2];
            for (int i = 0; i < quantidadeRotas; i++)
            {
                novo[i] = rotas[i];
            }
            rotas = novo;
        }

        RotaEntrega rota = new RotaEntrega(nome);
        rotas[quantidadeRotas] = rota;
        quantidadeRotas++;
        Log.Registrar("Rota criada para " + nome + ".");
        return rota;
    }

    private RotaEntrega SelecionarRota()
    {
        if (quantidadeRotas == 0)
        {
            Console.WriteLine("Nenhuma rota cadastrada. Crie uma na opção 4.");
            return null;
        }

        for (int i = 0; i < quantidadeRotas; i++)
        {
            Console.WriteLine((i + 1) + " - " + rotas[i].Entregador);
        }

        int numero = LerInteiro("Rota (0 - voltar): ");
        if (numero == 0)
        {
            return null;
        }
        if (numero < 1 || numero > quantidadeRotas)
        {
            throw new ArgumentException("Rota inválida.");
        }
        return rotas[numero - 1];
    }

    private void OperarRota(RotaEntrega rota)
    {
        while (true)
        {
            Console.WriteLine("\nEntregador: " + rota.Entregador);
            string opcao = LerOpcao("1 - Listar rota\n2 - Listar em sentido inverso\n3 - Ordenar só a exibição" +
                "\n4 - Buscar pacote\n5 - Antecipar pacote\n6 - Adiar pacote\n7 - Próximo endereço" +
                "\n8 - Endereço anterior\n9 - Confirmar entrega\n10 - Cancelar pacote e devolver ao estoque" +
                "\n11 - Inserir próximo pedido da fila\n0 - Voltar");
            if (opcao == null || opcao == "0")
            {
                return;
            }

            try
            {
                switch (opcao)
                {
                    case "1": MostrarRota(rota.Listar(false, 0)); break;
                    case "2": MostrarRota(rota.Listar(true, 0)); break;
                    case "3":
                        int criterio = LerInteiro("Ordem (1 - cliente, 2 - peso, 3 - valor): ");
                        if (criterio < 1 || criterio > 3)
                        {
                            throw new ArgumentException("Critério inválido.");
                        }
                        MostrarRota(rota.Listar(false, criterio));
                        break;
                    case "4":
                        Pedido pedido = rota.Buscar(LerInteiro("ID do pedido: "));
                        if (pedido == null)
                        {
                            Console.WriteLine("Pedido não encontrado na rota.");
                        }
                        else
                        {
                            MostrarPedido(pedido, true);
                        }
                        break;
                    case "5":
                    case "6":
                        bool mudou = rota.MudarPrioridade(LerInteiro("ID do pedido: "), opcao == "5");
                        if (mudou)
                        {
                            Console.WriteLine("Prioridade alterada.");
                        }
                        else
                        {
                            Console.WriteLine("Pedido não encontrado ou no limite da rota.");
                        }
                        break;
                    case "7":
                    case "8":
                        Pedido destino = rota.Navegar(opcao == "7");
                        if (destino == null)
                        {
                            Console.WriteLine("Não há endereço nesse sentido.");
                        }
                        else
                        {
                            Console.WriteLine("Endereço: " + destino.Endereco);
                        }
                        break;
                    case "9":
                        rota.Entregar(LerInteiro("ID do pedido: "));
                        Console.WriteLine("Entrega confirmada.");
                        break;
                    case "10":
                        rota.Cancelar(LerInteiro("ID do pedido: "), catalogo);
                        Console.WriteLine("Pedido cancelado e estoque devolvido.");
                        break;
                    case "11": Despachar(rota); break;
                    default: Console.WriteLine("Opção inválida."); break;
                }
            }
            catch (Exception erro)
            {
                Console.WriteLine(erro.Message);
            }
        }
    }

    private void MenuHistorico()
    {
        RotaEntrega rota = SelecionarRota();
        if (rota == null)
        {
            return;
        }

        while (true)
        {
            Console.WriteLine("\nHistórico de " + rota.Entregador + " (mais recente primeiro):");
            rota.MostrarHistorico();
            Console.Write("1 - Desfazer último endereço | 0 - Voltar: ");
            string opcao = Console.ReadLine();
            if (opcao == null || opcao == "0")
            {
                return;
            }
            if (opcao == "1")
            {
                string endereco = rota.Retornar();
                if (endereco == null)
                {
                    Console.WriteLine("Não há endereço anterior no histórico.");
                }
                else
                {
                    Console.WriteLine("Retorno para: " + endereco);
                }
            }
            else
            {
                Console.WriteLine("Opção inválida.");
            }
        }
    }

    private static void MostrarRota(Pedido[] pedidos)
    {
        if (pedidos.Length == 0)
        {
            Console.WriteLine("Rota vazia.");
        }
        for (int i = 0; i < pedidos.Length; i++)
        {
            MostrarPedido(pedidos[i], false);
        }
    }

    private static void MostrarPedido(Pedido pedido, bool detalhes)
    {
        Console.WriteLine("Pedido " + pedido.Id + " | " + pedido.Cliente + " | " + pedido.Endereco +
            " | " + pedido.PesoTotal + " g | R$ " + pedido.ValorTotal.ToString("F2"));
        if (detalhes)
        {
            for (int i = 0; i < pedido.QuantidadeItens; i++)
            {
                ItemPedido item = pedido.ObterItem(i);
                Console.WriteLine("  " + item.Produto.Sku + " - " + item.Produto.Nome + " x" + item.Quantidade);
            }
        }
    }

    private static string LerOpcao(string menu)
    {
        Console.WriteLine(menu);
        Console.Write("Escolha: ");
        return Console.ReadLine();
    }

    private static string LerTexto(string mensagem)
    {
        Console.Write(mensagem);
        string texto = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(texto))
        {
            throw new ArgumentException("Preencha o campo.");
        }
        return texto.Trim();
    }

    private static int LerInteiro(string mensagem)
    {
        if (!int.TryParse(LerTexto(mensagem), out int numero))
        {
            throw new ArgumentException("Informe um número inteiro.");
        }
        return numero;
    }
}
