using System;

public class Produto
{
    public string Sku { get; }
    public string Nome { get; }
    public string Categoria { get; }
    public decimal Preco { get; }
    public int PesoGramas { get; }
    public int Estoque { get; private set; }

    public Produto(
        string sku,
        string nome,
        string categoria,
        decimal preco,
        int pesoGramas,
        int estoqueInicial = 0)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("Informe o SKU do produto.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Informe o nome do produto.");

        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("Informe a categoria do produto.");

        if (preco < 0)
            throw new ArgumentException("O preço não pode ser negativo.");

        if (pesoGramas < 0)
            throw new ArgumentException("O peso não pode ser negativo.");

        if (estoqueInicial < 0)
            throw new ArgumentException("O estoque inicial não pode ser negativo.");

        Sku = sku;
        Nome = nome;
        Categoria = categoria;
        Preco = preco;
        PesoGramas = pesoGramas;
        Estoque = estoqueInicial;
    }

    public void AlterarEstoque(int quantidade)
    {
        long novoEstoque = (long)Estoque + quantidade;

        if (novoEstoque < 0 || novoEstoque > int.MaxValue)
            throw new ArgumentException("A alteração deixaria o estoque fora do intervalo válido.");

        Estoque = (int)novoEstoque;
    }
}
