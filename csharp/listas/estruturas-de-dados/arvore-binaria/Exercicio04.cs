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

    public int Altura()
    {
        return Altura(raiz);
    }

    private int Altura(No i)
    {
        if (i == null)
            return -1;

        int alturaEsq = Altura(i.Esq);
        int alturaDir = Altura(i.Dir);

        if (alturaEsq > alturaDir)
            return alturaEsq + 1;
        else
            return alturaDir + 1;
    }
}

class Exercicio04
{
    static void Main()
    {
        ArvoreBinaria arvore = new ArvoreBinaria();
        int[] valores = { 10, 5, 15, 3, 7, 12, 18, 1 };

        foreach (int valor in valores)
            arvore.Inserir(valor);

        Console.WriteLine("Altura da arvore: " + arvore.Altura());
    }
}
