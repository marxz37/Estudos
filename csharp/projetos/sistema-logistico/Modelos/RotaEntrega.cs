class RotaEntrega
{
    private string entregador;
    private ListaDuplaRota pacotes;
    private PilhaHistorico historico;

    public string Entregador
    {
        get { return entregador; }
    }

    public RotaEntrega(string entregador)
    {
        this.entregador = entregador;
        pacotes = new ListaDuplaRota();
        historico = new PilhaHistorico();
    }

    public void Inserir(Pedido pedido)
    {
        pacotes.Inserir(pedido);
        Log.Registrar("Rota de " + entregador + ": pedido " + pedido.Id + " inserido.");
    }

    public Pedido Buscar(int id)
    {
        return pacotes.Buscar(id);
    }

    public bool MudarPrioridade(int id, bool subir)
    {
        bool mudou;
        string direcao;
        if (subir)
        {
            mudou = pacotes.MoverParaCima(id);
            direcao = "antecipado";
        }
        else
        {
            mudou = pacotes.MoverParaBaixo(id);
            direcao = "adiado";
        }

        if (mudou)
        {
            Log.Registrar("Rota de " + entregador + ": pedido " + id + " " + direcao + ".");
        }
        return mudou;
    }

    public void Cancelar(int id, CatalogoProdutos catalogo)
    {
        Pedido pedido = Buscar(id);
        if (pedido == null)
        {
            throw new ArgumentException("Pedido não encontrado na rota.");
        }

        catalogo.DevolverEstoque(pedido);
        pacotes.Remover(id);
        Log.Registrar("Rota de " + entregador + ": pedido " + id + " cancelado e estoque devolvido.");
    }

    public void Entregar(int id)
    {
        Pedido pedido = Buscar(id);
        if (pedido == null)
        {
            throw new ArgumentException("Pedido não encontrado na rota.");
        }

        pacotes.Posicionar(pedido);
        Visitar(pedido);
        pacotes.Remover(id);
        Log.Registrar("Rota de " + entregador + ": pedido " + id + " entregue em " + pedido.Endereco + ".");
    }

    public Pedido[] Listar(bool inverso, int criterio)
    {
        Pedido[] pedidos = pacotes.ParaVetor(inverso);
        if (criterio != 0)
        {
            OrdenacaoPedidos.Ordenar(pedidos, criterio);
        }
        return pedidos;
    }

    public Pedido Navegar(bool avancar)
    {
        Pedido pedido = pacotes.Navegar(avancar);
        if (pedido != null)
        {
            Visitar(pedido);
        }
        return pedido;
    }

    private void Visitar(Pedido pedido)
    {
        if (historico.ConsultarTopo() != pedido)
        {
            historico.Empilhar(pedido);
            Log.Registrar("Rota de " + entregador + ": endereço visitado: " + pedido.Endereco + ".");
        }
    }

    public string Retornar()
    {
        Pedido saida = historico.Desempilhar();
        if (saida == null)
        {
            return null;
        }

        Pedido destino = historico.ConsultarTopo();
        pacotes.Posicionar(destino);
        if (destino == null)
        {
            Log.Registrar("Rota de " + entregador + ": último endereço retirado, sem endereço anterior.");
            return null;
        }

        Log.Registrar("Rota de " + entregador + ": retorno para " + destino.Endereco + ".");
        return destino.Endereco;
    }

    public void MostrarHistorico()
    {
        historico.Mostrar();
    }
}
