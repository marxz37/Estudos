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

    public int[] CaminharCentral()
    {
        int[] vetor = new int[ContarNos(raiz)];
        int posicao = 0;
        CaminharCentral(raiz, vetor, ref posicao);
        return vetor;
    }

    private void CaminharCentral(No i, int[] vetor, ref int posicao)
    {
        if (i != null)
        {
        CaminharCentral(i.Esq, vetor, ref posicao);
        vetor[posicao] = i.Elemento;
        posicao++;
        CaminharCentral(i.Dir, vetor, ref posicao);
        }
    }

    private int ContarNos(No i)
    {
        if (i == null)
            return 0;

        return 1 + ContarNos(i.Esq) + ContarNos(i.Dir);
    }
}

class Exercicio07
{
    static void Main()
    {
        ArvoreBinaria arvore = new ArvoreBinaria();
        int[] valores = { 10, 5, 15, 3, 7, 12, 18 };

        foreach (int valor in valores)
            arvore.Inserir(valor);

        int[] resultado = arvore.CaminharCentral();
        Console.WriteLine("CaminharCentral: " + string.Join(" ", resultado));
    }
}
