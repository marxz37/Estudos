using System;
class ArvoreBinaria
{
    private No raiz;

    public No Raiz
    {
        get => raiz;
        set => raiz = value;
    }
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
        {
            i = new No(x);
        }
        else if (x < i.Elemento)
        {
            i.Esq = Inserir(x, i.Esq);
        }
        else if (x > i.Elemento)
        {
            i.Dir = Inserir(x, i.Dir);
        }
        else
        {
            throw new Exception("Erro!");
        }
        return i;
    }
    public int ContarFolhas()
    {
        return ContarFolhas(raiz);
    }
    private int ContarFolhas(No i)
    {
        int Contar(No i)
        {
            if (i == null) return 0;

            if (i.Dir == null && i.Esq == null) return 1;

            return Contar(i.Esq) + Contar(i.Dir);
        }

        return Contar(i);
    }
    public int ContarNosInternos()
    {
        return ContarNosInternos(raiz);
    }

    private int ContarNosInternos(No i)
    {
        if (i == null) return 0;

        if (i.Esq == null && i.Dir == null) return 0;

        return 1 + ContarNosInternos(i.Esq) + ContarNosInternos(i.Dir);
    }
}
class No
{
    private int elemento;
    private No esq;
    private No dir;

    public int Elemento
    {
        get => elemento;
        set => elemento = value;
    }
    public No Esq
    {
        get => esq;
        set => esq = value;
    }
    public No Dir
    {
        get => dir;
        set => dir = value;
    }
    public No(int elemento)
    {
        Elemento = elemento;
        Esq = null;
        Dir = null;
    }
    public No(int elemento, No esq, No dir)
    {
        Elemento = elemento;
        Esq = esq;
        Dir = dir;
    }
}
class Program
{
    static void Main()
    {
        ArvoreBinaria arv1 = new ArvoreBinaria();

        arv1.Inserir(5);
        arv1.Inserir(2);
        arv1.Inserir(6);
        arv1.Inserir(7);
        arv1.Inserir(9);
        arv1.Inserir(4);

        int qntFolhas = arv1.ContarFolhas();
        int qntNosInternos = arv1.ContarNosInternos();

        Console.WriteLine("Quantidade nós folhas: " + qntFolhas);
        Console.WriteLine("Quantidade nós internos: " + qntNosInternos);
    }
}
