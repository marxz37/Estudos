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

    public int ContarIntervalo(int a, int b)
    {
        return ContarIntervalo(raiz, a, b);
    }

    private int ContarIntervalo(No i, int a, int b)
    {
        if (i == null)
            return 0;

        int quantidade = 0;

        if (i.Elemento >= a && i.Elemento <= b)
            quantidade = 1;

        quantidade += ContarIntervalo(i.Esq, a, b);
        quantidade += ContarIntervalo(i.Dir, a, b);

        return quantidade;
    }
}

class Exercicio06
{
    static void Main()
    {
        ArvoreBinaria arvore = new ArvoreBinaria();
        int[] valores = { 10, 5, 15, 3, 7, 12, 18 };

        foreach (int valor in valores)
            arvore.Inserir(valor);

        Console.Write("Digite A: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Digite B: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("Quantidade no intervalo: " + arvore.ContarIntervalo(a, b));
    }
}
