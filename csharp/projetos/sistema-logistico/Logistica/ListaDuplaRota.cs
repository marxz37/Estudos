class CelulaRota
{
    private Pedido elemento;
    private CelulaRota prox;
    private CelulaRota ant;

    public Pedido Elemento
    {
        get { return elemento; }
    }

    public CelulaRota Prox
    {
        get { return prox; }
        set { prox = value; }
    }

    public CelulaRota Ant
    {
        get { return ant; }
        set { ant = value; }
    }

    public CelulaRota(Pedido elemento)
    {
        this.elemento = elemento;
    }
}

class ListaDuplaRota
{
    private CelulaRota primeiro;
    private CelulaRota ultimo;
    private CelulaRota atual;
    private int quantidade;

    public ListaDuplaRota()
    {
        primeiro = new CelulaRota(null);
        ultimo = primeiro;
    }

    public void Inserir(Pedido pedido)
    {
        InserirDepois(ultimo, new CelulaRota(pedido));
        quantidade++;
    }

    private void InserirDepois(CelulaRota anterior, CelulaRota nova)
    {
        nova.Ant = anterior;
        nova.Prox = anterior.Prox;

        if (anterior.Prox == null)
        {
            ultimo = nova;
        }
        else
        {
            anterior.Prox.Ant = nova;
        }
        anterior.Prox = nova;
    }

    private CelulaRota BuscarCelula(int id)
    {
        for (CelulaRota i = primeiro.Prox; i != null; i = i.Prox)
        {
            if (i.Elemento.Id == id)
            {
                return i;
            }
        }
        return null;
    }

    public Pedido Buscar(int id)
    {
        CelulaRota celula = BuscarCelula(id);
        if (celula == null)
        {
            return null;
        }
        return celula.Elemento;
    }

    private void Soltar(CelulaRota celula)
    {
        CelulaRota anterior = celula.Ant;
        anterior.Prox = celula.Prox;
        if (celula.Prox == null)
        {
            ultimo = anterior;
        }
        else
        {
            celula.Prox.Ant = anterior;
        }
        celula.Ant = null;
        celula.Prox = null;
    }

    public bool Remover(int id)
    {
        CelulaRota removida = BuscarCelula(id);
        if (removida == null)
        {
            return false;
        }

        if (atual == removida)
        {
            atual = removida.Ant;
            if (atual == primeiro)
            {
                atual = null;
            }
        }

        Soltar(removida);
        quantidade--;
        return true;
    }

    public bool MoverParaCima(int id)
    {
        CelulaRota celula = BuscarCelula(id);
        if (celula == null || celula.Ant == primeiro)
        {
            return false;
        }

        CelulaRota anterior = celula.Ant.Ant;
        Soltar(celula);
        InserirDepois(anterior, celula);
        return true;
    }

    public bool MoverParaBaixo(int id)
    {
        CelulaRota celula = BuscarCelula(id);
        if (celula == null || celula.Prox == null)
        {
            return false;
        }

        CelulaRota proxima = celula.Prox;
        Soltar(celula);
        InserirDepois(proxima, celula);
        return true;
    }

    public Pedido Navegar(bool avancar)
    {
        CelulaRota destino;
        if (avancar)
        {
            if (atual == null)
            {
                destino = primeiro.Prox;
            }
            else
            {
                destino = atual.Prox;
            }
        }
        else if (atual == null)
        {
            destino = ultimo;
        }
        else
        {
            destino = atual.Ant;
        }

        if (destino == null || destino == primeiro)
        {
            return null;
        }

        atual = destino;
        return atual.Elemento;
    }

    public void Posicionar(Pedido pedido)
    {
        if (pedido == null)
        {
            atual = null;
        }
        else
        {
            atual = BuscarCelula(pedido.Id);
        }
    }

    public Pedido[] ParaVetor(bool inverso)
    {
        Pedido[] pedidos = new Pedido[quantidade];
        CelulaRota celula = primeiro.Prox;
        if (inverso)
        {
            celula = ultimo;
        }

        for (int i = 0; i < quantidade; i++)
        {
            pedidos[i] = celula.Elemento;
            if (inverso)
            {
                celula = celula.Ant;
            }
            else
            {
                celula = celula.Prox;
            }
        }

        return pedidos;
    }
}
