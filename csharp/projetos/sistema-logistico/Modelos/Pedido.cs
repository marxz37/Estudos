using System;

class ItemPedido
{
    private Produto produto;
    private int quantidade;

    public Produto Produto
    {
        get { return produto; }
    }

    public int Quantidade
    {
        get { return quantidade; }
        set { quantidade = value; }
    }

    public ItemPedido(Produto produto, int quantidade)
    {
        this.produto = produto;
        this.quantidade = quantidade;
    }
}

class Pedido
{
    private int id;
    private string cliente;
    private string endereco;
    private ItemPedido[] itens;
    private int quantidadeItens;
    private decimal valorTotal;
    private long pesoTotal;

    public int Id
    {
        get { return id; }
    }

    public string Cliente
    {
        get { return cliente; }
    }

    public string Endereco
    {
        get { return endereco; }
    }

    public int QuantidadeItens
    {
        get { return quantidadeItens; }
    }

    public decimal ValorTotal
    {
        get { return valorTotal; }
    }

    public long PesoTotal
    {
        get { return pesoTotal; }
    }

    public Pedido(int id, string cliente, string endereco)
    {
        this.id = id;
        this.cliente = cliente;
        this.endereco = endereco;
        itens = new ItemPedido[4];
    }

    public ItemPedido ObterItem(int posicao)
    {
        return itens[posicao];
    }

    public void AdicionarItem(Produto produto, int quantidade)
    {
        if (quantidade <= 0)
        {
            throw new Exception("A quantidade deve ser positiva.");
        }

        int posicao = 0;
        while (posicao < quantidadeItens && itens[posicao].Produto.Sku != produto.Sku)
        {
            posicao++;
        }

        int anterior = 0;
        if (posicao < quantidadeItens)
        {
            anterior = itens[posicao].Quantidade;
        }

        if (quantidade > produto.Estoque - anterior)
        {
            throw new Exception("Estoque insuficiente para " + produto.Sku + ".");
        }

        decimal novoValor = valorTotal + produto.Preco * quantidade;
        long pesoItem = (long)produto.PesoGramas * quantidade;
        if (pesoItem > long.MaxValue - pesoTotal)
        {
            throw new Exception("O peso total do pedido excede o limite.");
        }

        if (posicao < quantidadeItens)
        {
            itens[posicao].Quantidade = anterior + quantidade;
        }
        else
        {
            if (quantidadeItens == itens.Length)
            {
                ItemPedido[] novo = new ItemPedido[itens.Length * 2];
                for (int i = 0; i < quantidadeItens; i++)
                {
                    novo[i] = itens[i];
                }
                itens = novo;
            }

            itens[quantidadeItens] = new ItemPedido(produto, quantidade);
            quantidadeItens++;
        }

        valorTotal = novoValor;
        pesoTotal += pesoItem;
    }
}
