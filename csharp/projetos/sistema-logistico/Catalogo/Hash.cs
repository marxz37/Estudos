using System;
using System.Collections.Generic;

public class Hash
{
    private Dictionary<string, Produto> tabela;

    public Hash(int tamanho = 200, int reserva = 50)
    {
        if (tamanho <= 0 || reserva < 0)
            throw new ArgumentException("Tamanho e reserva inválidos.");

        tabela = new Dictionary<string, Produto>(tamanho + reserva);
    }

    public bool Inserir(Produto produto)
    {
        if (tabela.ContainsKey(produto.Sku))
            return false;

        tabela.Add(produto.Sku, produto);
        return true;
    }

    public Produto Buscar(string sku)
    {
        if (tabela.TryGetValue(sku, out Produto produto))
            return produto;

        return null;
    }

    public Produto[] ObterTabela()
    {
        Produto[] produtos = new Produto[tabela.Count];
        tabela.Values.CopyTo(produtos, 0);
        return produtos;
    }
}
