using System;
class Celula
{
    private int elemento;
    private Celula? prox;
    public Celula(int elemento = 0)
    {
        this.elemento = elemento;
        this.prox = null;
    }
    public Celula? Prox
    {
        get { return prox; }
        set { prox = value; }
    }
    public int Elemento
    {
        get { return elemento; }
        set { elemento = value; }
    }
}
class Lista
{
    private Celula primeiro, ultimo;
    public Celula Primeiro
    {
        get { return primeiro; }
        set { primeiro = value; }
    }
    public Celula Ultimo
    {
        get { return ultimo; }
        set { ultimo = value; }
    }

    public Lista()
    {
        primeiro = new Celula();
        ultimo = primeiro;
    }

    public void InserirInicio(int x)
    {
        Celula tmp = new Celula(x);
        tmp.Prox = primeiro.Prox;
        primeiro.Prox = tmp;

        if (primeiro == ultimo)
        {
            ultimo = tmp;
        }

    }

    public void InserirFim(int x)
    {
        Celula nova = new Celula(x);
        ultimo.Prox = nova;
        ultimo = nova;
    }

    public void Inserir(int x, int pos)
    {
        int tamanho = Tamanho();

        if (pos < 0 || pos > tamanho)
        {
            throw new Exception("Erro!");
        }
        else if (pos == 0)
        {
            InserirInicio(x);
        }
        else if (pos == tamanho)
        {
            InserirFim(x);
        }
        else
        {
            Celula i = primeiro;

            for (int j = 0; j < pos; j++, i = i.Prox!);

            Celula tmp = new Celula(x);
            tmp.Prox = i.Prox;
            i.Prox = tmp;

        }
    }

    public int RemoverInicio()
    {
        if (primeiro == ultimo)
        {
            throw new Exception("Erro!");
        }

        Celula tmp = primeiro;
        primeiro = primeiro.Prox!;

        int elemento = primeiro.Elemento;

        tmp.Prox = null;

        return elemento;
    }

    public int RemoverFim()
    {
        if (primeiro == ultimo)
        {
            throw new Exception("Erro!");
        }

        Celula i;

        for (i = primeiro; i.Prox != ultimo; i = i.Prox!);

        int elemento = ultimo.Elemento;

        ultimo = i;
        ultimo.Prox = null;

        return elemento;
    }

    public int Remover(int pos)
    {
        int elemento, tamanho = Tamanho();

        if (primeiro == ultimo || pos < 0 || pos >= tamanho)
        {
            throw new Exception("Erro!");
        }
        else if (pos == 0)
        {
            elemento = RemoverInicio();
        }
        else if (pos == tamanho - 1)
        {
            elemento = RemoverFim();
        }
        else
        {
            Celula i = primeiro;

            for (int j = 0; j < pos; j++, i = i.Prox!);

            Celula tmp = i.Prox!;
            elemento = tmp.Elemento;

            i.Prox = tmp.Prox;
            tmp.Prox = null;

        }

        return elemento;
    }

    public int Tamanho()
    {
        int tam = 0;

        for (Celula i = primeiro; i != ultimo; i = i.Prox!)
        {
            tam++;
        }

        return tam;
    }

    public void Mostrar()
    {
        Console.Write("[ ");

        for (Celula? i = primeiro.Prox; i != null; i = i.Prox)
        {
            Console.Write(i.Elemento + " ");
        }

        Console.WriteLine("]");
    }
}
class Hash
{
    private Lista[] lista;
    private int NULO;
    private int quantLista = 0;

    public Lista[] Lista
    {
        get => lista;
        set => lista = value;
    }
    public void Inserir(int num)
    {
        if (num == NULO || Pesquisar(num))
            return;

        int index = HashCalculo(num);

        Lista[index].InserirFim(num);
        quantLista++;
    }
    public bool Pesquisar(int num)
    {
        int index = HashCalculo(num);

        for (Celula? i = Lista[index].Primeiro.Prox; i != null; i = i.Prox)
        {
            if(i.Elemento == num)
                return true;
        }
        return false;
    }
    public int Remover(int num)
    {
        int index = HashCalculo(num);
        int tmp = 0;

        for (Celula? i = Lista[index].Primeiro.Prox; i != null; i = i.Prox)
        {   
            if(i.Elemento == num)
            {
                Lista[index].Remover(tmp);
                quantLista--;
                return num;
            }
            tmp++;
        }
        return NULO;
    }
    public int HashCalculo(int num)
    { 
        int index = num % Lista.Length;
        return index < 0 ? index + Lista.Length : index;
    }

    public Hash(int tam)
    {
        lista = new Lista[tam];
        NULO = -1;
        for (int i = 0; i < Lista.Length; i++)
        {
            Lista[i] = new Lista();
        }
    }
}
class Program
{
    static void Main()
    {
        Hash test = new Hash(10);

        test.Inserir(5);
        test.Inserir(15);
        test.Inserir(25);
        test.Inserir(6);
        test.Inserir(7);

        Console.WriteLine(test.Pesquisar(5));
        Console.WriteLine(test.Pesquisar(15));
        Console.WriteLine(test.Pesquisar(25));

        Console.WriteLine(test.Pesquisar(0));

        Console.WriteLine(test.Remover(15));

        Console.WriteLine(test.Pesquisar(5));
        Console.WriteLine(test.Pesquisar(15));
        Console.WriteLine(test.Pesquisar(25));

        test.Inserir(25);
        Console.WriteLine(test.Remover(25));
        Console.WriteLine(test.Pesquisar(25));
    }
}
