using System;
using System.Globalization;
using System.IO;
using NoAvl;

internal class CatalogoProdutos
{
    private const string CabecalhoOriginal = "SKU;Nome;Categoria;Preco;PesoGramas";
    private const string CabecalhoComEstoque = CabecalhoOriginal + ";Estoque";
    private Hash produtos;
    private AVL categorias;
    private string caminhoCSV;

    public CatalogoProdutos()
    {
        this.produtos = new Hash();
        this.categorias = new AVL();

        this.caminhoCSV = Path.Combine(
            AppContext.BaseDirectory,
            "produtos_catalogo.csv"
        );
        CarregarCSV();
    }

    private Produto ConverterLinha(string linha)
    {
        string[] campos = linha.Split(';');

        if (campos.Length != 5 && campos.Length != 6)
            throw new FormatException("Linha inválida.");

        decimal preco = ConverterPreco(campos[3]);

        int pesoGramas = int.Parse(campos[4]);

        int estoque = 0;

        if (campos.Length == 6 && !string.IsNullOrWhiteSpace(campos[5]))
            estoque = int.Parse(campos[5]);

        return new Produto(
            campos[0],
            campos[1],
            campos[2],
            preco,
            pesoGramas,
            estoque
        );
    }

    public static decimal ConverterPreco(string texto)
    {
        try
        {
            return decimal.Parse(texto.Replace(',', '.'), CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            throw new FormatException("Preço inválido.");
        }
        catch (OverflowException)
        {
            throw new FormatException("Preço fora do limite.");
        }
    }

    private void CarregarCSV()
    {
        using StreamReader sr = new StreamReader(caminhoCSV);

        string cabecalho = sr.ReadLine();
        if (cabecalho != CabecalhoOriginal && cabecalho != CabecalhoComEstoque)
        {
            throw new FormatException("Cabeçalho inválido no CSV de produtos.");
        }

        int numeroLinha = 2;
        string linha = sr.ReadLine();
        while (linha != null)
        {
            if (!string.IsNullOrWhiteSpace(linha))
            {
                try
                {
                    Produto produto = ConverterLinha(linha);
                    InserirProduto(produto);
                }
                catch (Exception erro)
                {
                    throw new FormatException("CSV, linha " + numeroLinha + ": " + erro.Message);
                }
            }

            linha = sr.ReadLine();
            numeroLinha++;
        }
    }

    private void InserirProduto(Produto produto)
    {
        bool resultado = produtos.Inserir(produto);

        if (resultado == false)
            throw new ArgumentException(
                "Não foi possível inserir na Hash.");

        categorias.Inserir(produto);
    }

    public void CadastrarProduto(Produto produto)
    {
        Produto[] anteriores = ListarProdutos();
        InserirProduto(produto);

        try
        {
            AtualizarCSV();
        }
        catch
        {
            produtos = new Hash();
            categorias = new AVL();
            for (int i = 0; i < anteriores.Length; i++)
            {
                InserirProduto(anteriores[i]);
            }
            throw;
        }

        Log.Registrar($"Produto {produto.Sku} cadastrado.");
    }

    private string ConverterProduto(Produto produto)
    {
        return produto.Sku + ";" +
               produto.Nome + ";" +
               produto.Categoria + ";" +
               produto.Preco.ToString(CultureInfo.InvariantCulture) + ";" +
               produto.PesoGramas + ";" +
               produto.Estoque;
    }

    private void AtualizarCSV()
    {
        using StreamWriter sw = new StreamWriter(caminhoCSV, false);

        sw.WriteLine(CabecalhoComEstoque);

        Produto[] tabela = produtos.ObterTabela();

        for (int i = 0; i < tabela.Length; i++)
        {
            Produto produto = tabela[i];
            if (produto != null)
            {
                sw.WriteLine(ConverterProduto(produto));
            }
        }
    }

    public Produto BuscarPorSKU(string sku)
    {
        return produtos.Buscar(sku);
    }

    public Produto[] BuscarPorCategoria(string c)
    {
        No categoria = categorias.Pesquisar(c);

        if (categoria == null)
            throw new ArgumentException("Categoria não encontrada.");

        Produto[] resultado = new Produto[categoria.quantidade];

        for (int i = 0; i < categoria.quantidade; i++)
        {
            resultado[i] = categoria.produtos[i];
        }

        return resultado;
    }

    public int AlterarEstoque(string sku, int variacao)
    {
        Produto produto = BuscarPorSKU(sku);

        if (produto == null)
            throw new ArgumentException("Produto não encontrado.");

        produto.AlterarEstoque(variacao);

        try
        {
            AtualizarCSV();
        }
        catch
        {
            produto.AlterarEstoque(-variacao);
            throw;
        }

        Log.Registrar(
            $"Estoque de {sku} alterado. Variação: {variacao}. " +
            $"Estoque atual: {produto.Estoque}."
        );

        return produto.Estoque;
    }

    public void BaixarEstoque(Pedido pedido)
    {
        AlterarEstoquePedido(pedido, -1, "baixado");
    }

    public void DevolverEstoque(Pedido pedido)
    {
        AlterarEstoquePedido(pedido, 1, "devolvido");
    }

    private void AlterarEstoquePedido(Pedido pedido, int sinal, string operacao)
    {
        for (int i = 0; i < pedido.QuantidadeItens; i++)
        {
            ItemPedido item = pedido.ObterItem(i);
            long saldo = (long)item.Produto.Estoque + sinal * item.Quantidade;
            if (saldo < 0)
            {
                throw new ArgumentException("Estoque insuficiente para " + item.Produto.Sku + ".");
            }
            if (saldo > int.MaxValue)
            {
                throw new ArgumentException("Estoque excede o limite para " + item.Produto.Sku + ".");
            }
        }

        MovimentarItens(pedido, sinal);
        try
        {
            AtualizarCSV();
        }
        catch
        {
            MovimentarItens(pedido, -sinal);
            throw;
        }

        Log.Registrar("Estoque " + operacao + " para o pedido " + pedido.Id + ".");
    }

    private void MovimentarItens(Pedido pedido, int sinal)
    {
        for (int i = 0; i < pedido.QuantidadeItens; i++)
        {
            ItemPedido item = pedido.ObterItem(i);
            item.Produto.AlterarEstoque(sinal * item.Quantidade);
        }
    }

    public Produto[] ListarProdutos()
    {
        Produto[] tabela = produtos.ObterTabela();

        int quantidade = 0;

        for (int i = 0; i < tabela.Length; i++)
        {
            if (tabela[i] != null)
                quantidade++;
        }

        Produto[] resultado = new Produto[quantidade];

        int j = 0;

        for (int i = 0; i < tabela.Length; i++)
        {
            Produto produto = tabela[i];
            if (produto != null)
            {
                resultado[j] = produto;
                j++;
            }
        }

        return resultado;
    }

    public Produto[] OrdenarProdutos(Produto[] produtos, int criterio)
    {
        if (criterio < 1 || criterio > 3)
            throw new ArgumentException("Critério inválido.");

        Produto[] copia = new Produto[produtos.Length];

        for (int i = 0; i < produtos.Length; i++)
        {
            copia[i] = produtos[i];
        }

        MergeSort(copia, 0, copia.Length - 1, criterio);

        return copia;
    }

    private void MergeSort(
        Produto[] array, int esq, int dir, int criterio)
    {
        if (esq < dir)
        {
            int meio = (esq + dir) / 2;

            MergeSort(array, esq, meio, criterio);
            MergeSort(array, meio + 1, dir, criterio);

            Intercalar(array, esq, meio, dir, criterio);
        }
    }

    private void Intercalar(
        Produto[] array, int esq, int meio, int dir, int criterio)
    {
        Produto[] aux = new Produto[dir - esq + 1];

        int i = esq;
        int j = meio + 1;
        int k = 0;

        while (i <= meio && j <= dir)
        {
            if (Comparar(array[i], array[j], criterio) <= 0)
            {
                aux[k] = array[i];
                i++;
            }
            else
            {
                aux[k] = array[j];
                j++;
            }

            k++;
        }

        while (i <= meio)
        {
            aux[k] = array[i];
            i++;
            k++;
        }

        while (j <= dir)
        {
            aux[k] = array[j];
            j++;
            k++;
        }

        for (int x = 0; x < aux.Length; x++)
        {
            array[esq + x] = aux[x];
        }
    }

    private int Comparar(Produto a, Produto b, int criterio)
    {
        switch (criterio)
        {
            case 1:
                return a.Nome.CompareTo(b.Nome);

            case 2:
                return a.PesoGramas.CompareTo(b.PesoGramas);

            case 3:
                return a.Preco.CompareTo(b.Preco);

            default:
                throw new ArgumentException("Critério inválido.");
        }
    }
}
