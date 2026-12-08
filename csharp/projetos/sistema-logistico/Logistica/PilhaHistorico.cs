class CelulaHistorico
{
    private Pedido elemento;
    private CelulaHistorico prox;

    public Pedido Elemento
    {
        get { return elemento; }
    }

    public CelulaHistorico Prox
    {
        get { return prox; }
        set { prox = value; }
    }

    public CelulaHistorico(Pedido elemento, CelulaHistorico prox)
    {
        this.elemento = elemento;
        this.prox = prox;
    }
}

class PilhaHistorico
{
    private CelulaHistorico topo;
    private int quantidade;

    public bool TemEnderecoAnterior()
    {
        return quantidade > 1;
    }

    public void Empilhar(Pedido pedido)
    {
        topo = new CelulaHistorico(pedido, topo);
        if (quantidade < 10)
        {
            quantidade++;
            return;
        }

        CelulaHistorico atual = topo;
        for (int i = 1; i < 10; i++)
        {
            atual = atual.Prox;
        }
        atual.Prox = null;
    }

    public Pedido ConsultarTopo()
    {
        if (topo == null)
        {
            return null;
        }
        return topo.Elemento;
    }

    public Pedido Desempilhar()
    {
        if (topo == null)
        {
            return null;
        }

        Pedido pedido = topo.Elemento;
        topo = topo.Prox;
        quantidade--;
        return pedido;
    }

    public void Mostrar()
    {
        if (topo == null)
        {
            Console.WriteLine("Histórico vazio.");
        }

        for (CelulaHistorico atual = topo; atual != null; atual = atual.Prox)
        {
            Console.WriteLine(atual.Elemento.Endereco);
        }
    }
}
