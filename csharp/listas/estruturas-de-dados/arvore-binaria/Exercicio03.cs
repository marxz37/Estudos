using System;

class No
{
    public int Elemento { get; set; }
    public No Esq { get; set; }
    public No Dir { get; set; }

    public No(int elemento)
    {
        Elemento = elemento;
        Esq = null;
        Dir = null;
    }
}

class ArvoreBinaria
{
    private No raiz;

    public ArvoreBinaria()
    {
        raiz = null;
    }

    public void Inserir(int x)
    {
        raiz = Inserir(x, raiz);
    }

    private No Inserir(int x, No i)
    {
        if (i == null)
            i = new No(x);
        else if (x < i.Elemento)
            i.Esq = Inserir(x, i.Esq);
        else if (x > i.Elemento)
            i.Dir = Inserir(x, i.Dir);
        else
            throw new Exception("Elemento repetido!");

        return i;
    }

    public int Menor()
    {
        if (raiz == null)
            throw new Exception("Arvore vazia!");

        No i = raiz;
        while (i.Esq != null)
            i = i.Esq;

        return i.Elemento;
    }

    public int Maior()
    {
        if (raiz == null)
            throw new Exception("Arvore vazia!");

        No i = raiz;
        while (i.Dir != null)
            i = i.Dir;

        return i.Elemento;
    }
}

class Exercicio03
{
    static void Main()
    {
        ArvoreBinaria arvore = new ArvoreBinaria();
        int[] valores = { 10, 5, 15, 3, 7, 12, 18 };

        foreach (int valor in valores)
            arvore.Inserir(valor);

        Console.WriteLine("Menor elemento: " + arvore.Menor());
        Console.WriteLine("Maior elemento: " + arvore.Maior());
    }
}
