using System;

class Celula
{
    public int Elemento;
    public Celula? Prox;

    public Celula(int elemento)
    {
        Elemento = elemento;
    }
}

class Lista
{
    public Celula Primeiro { get; }
    private Celula ultimo;

    public Lista()
    {
        Primeiro = new Celula(0);
        ultimo = Primeiro;
    }

    public void InserirFim(int num)
    {
        Celula nova = new Celula(num);
        ultimo.Prox = nova;
        ultimo = nova;
    }

    public bool Pesquisar(int num)
    {
        for (Celula? i = Primeiro.Prox; i != null; i = i.Prox)
        {
            if (i.Elemento == num)
                return true;
        }
        return false;
    }

    public void Mostrar()
    {
        for (Celula? i = Primeiro.Prox; i != null; i = i.Prox)
        {
            Console.Write("[" + i.Elemento + "] -> ");
        }
        Console.WriteLine("fim");
    }
}

class Hash
{
    private Lista[] tabela;
    private int quantidade;

    public int Tamanho
    {
        get { return tabela.Length; }
    }

    public Hash(int tamanho)
    {
        tabela = CriarTabela(tamanho);
    }

    private Lista[] CriarTabela(int tamanho)
    {
        Lista[] nova = new Lista[tamanho];
        for (int i = 0; i < nova.Length; i++)
        {
            nova[i] = new Lista();
        }
        return nova;
    }

    public int HashCalculo(int num)
    {
        int index = num % tabela.Length;
        return index < 0 ? index + tabela.Length : index;
    }

    public void Inserir(int num)
    {
        if (Pesquisar(num))
            return;

        tabela[HashCalculo(num)].InserirFim(num);
        quantidade++;

        if ((double)quantidade / tabela.Length > 0.75)
        {
            Redimensionar();
        }
    }

    private void Redimensionar()
    {
        Lista[] antiga = tabela;
        tabela = CriarTabela(antiga.Length * 2);

        foreach (Lista lista in antiga)
        {
            for (Celula? i = lista.Primeiro.Prox; i != null; i = i.Prox)
            {
                tabela[HashCalculo(i.Elemento)].InserirFim(i.Elemento);
            }
        }
    }

    public bool Pesquisar(int num)
    {
        return tabela[HashCalculo(num)].Pesquisar(num);
    }

    public void Mostrar()
    {
        for (int i = 0; i < tabela.Length; i++)
        {
            if (tabela[i].Primeiro.Prox != null)
            {
                Console.Write(i + ": ");
                tabela[i].Mostrar();
            }
        }
    }
}

class Program
{
    static void Main()
    {
        Hash test = new Hash(11);
        int[] valores = { 5, 16, 27, 38, 1, 12, 23, 34, 45, 9, 20 };

        Console.WriteLine("Tamanho inicial: " + test.Tamanho);
        foreach (int num in valores)
        {
            int anterior = test.Tamanho;
            test.Inserir(num);

            if (test.Tamanho != anterior)
            {
                Console.WriteLine("Ao inserir " + num + ": tabela de " + anterior + " para " + test.Tamanho);
            }
        }

        test.Mostrar();
        Console.WriteLine("5 na tabela: " + test.Pesquisar(5));
        Console.WriteLine("45 na tabela: " + test.Pesquisar(45));
    }
}
