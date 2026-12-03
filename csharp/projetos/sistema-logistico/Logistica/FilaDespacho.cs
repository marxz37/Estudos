class FilaDespacho
{
    private Pedido[] pedidos;
    private int primeiro;
    private int ultimo;

    public FilaDespacho()
    {
        pedidos = new Pedido[10];
        primeiro = 0;
        ultimo = 0;
    }

    public void Enfileirar(Pedido pedido)
    {
        if ((ultimo + 1) % pedidos.Length == primeiro)
        {
            AumentarVetor();
        }

        pedidos[ultimo] = pedido;
        ultimo = (ultimo + 1) % pedidos.Length;
    }

    public Pedido ConsultarPrimeiro()
    {
        if (primeiro == ultimo)
        {
            return null;
        }
        return pedidos[primeiro];
    }

    public Pedido Desenfileirar()
    {
        if (primeiro == ultimo)
        {
            return null;
        }

        Pedido pedido = pedidos[primeiro];
        pedidos[primeiro] = null;
        primeiro = (primeiro + 1) % pedidos.Length;
        return pedido;
    }

    private void AumentarVetor()
    {
        Pedido[] novo = new Pedido[pedidos.Length * 2];
        int posicao = primeiro;
        int i = 0;

        while (posicao != ultimo)
        {
            novo[i] = pedidos[posicao];
            i++;
            posicao = (posicao + 1) % pedidos.Length;
        }

        pedidos = novo;
        primeiro = 0;
        ultimo = i;
    }
}
