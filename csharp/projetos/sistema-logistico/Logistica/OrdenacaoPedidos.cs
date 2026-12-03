class OrdenacaoPedidos
{
    public static void Ordenar(Pedido[] pedidos, int criterio)
    {
        if (criterio < 1 || criterio > 3)
        {
            throw new ArgumentException("Critério inválido.");
        }

        Pedido[] auxiliar = new Pedido[pedidos.Length];
        MergeSort(pedidos, auxiliar, 0, pedidos.Length - 1, criterio);
    }

    private static void MergeSort(Pedido[] pedidos, Pedido[] auxiliar, int inicio, int fim, int criterio)
    {
        if (inicio >= fim)
        {
            return;
        }

        int meio = inicio + (fim - inicio) / 2;
        MergeSort(pedidos, auxiliar, inicio, meio, criterio);
        MergeSort(pedidos, auxiliar, meio + 1, fim, criterio);
        Intercalar(pedidos, auxiliar, inicio, meio, fim, criterio);
    }

    private static void Intercalar(Pedido[] pedidos, Pedido[] auxiliar, int inicio, int meio, int fim, int criterio)
    {
        int esquerda = inicio;
        int direita = meio + 1;
        int posicao = inicio;

        while (esquerda <= meio && direita <= fim)
        {
            if (Comparar(pedidos[esquerda], pedidos[direita], criterio) <= 0)
            {
                auxiliar[posicao] = pedidos[esquerda];
                esquerda++;
            }
            else
            {
                auxiliar[posicao] = pedidos[direita];
                direita++;
            }
            posicao++;
        }

        while (esquerda <= meio)
        {
            auxiliar[posicao] = pedidos[esquerda];
            esquerda++;
            posicao++;
        }

        while (direita <= fim)
        {
            auxiliar[posicao] = pedidos[direita];
            direita++;
            posicao++;
        }

        for (int i = inicio; i <= fim; i++)
        {
            pedidos[i] = auxiliar[i];
        }
    }

    private static int Comparar(Pedido a, Pedido b, int criterio)
    {
        if (criterio == 1)
        {
            return a.Cliente.CompareTo(b.Cliente);
        }
        if (criterio == 2)
        {
            return a.PesoTotal.CompareTo(b.PesoTotal);
        }
        return a.ValorTotal.CompareTo(b.ValorTotal);
    }
}
