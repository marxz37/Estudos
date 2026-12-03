using System;
class Celula
{
    private string elemento;
    private Celula? prox;
    public Celula(string elemento = "")
    {
        this.elemento = elemento;
        this.prox = null;
    }
    public Celula? Prox
    {
        get { return prox; }
        set { prox = value; }
    }
    public string Elemento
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

    public void InserirInicio(string x)
    {
        Celula tmp = new Celula(x);
        tmp.Prox = primeiro.Prox;
        primeiro.Prox = tmp;

        if (primeiro == ultimo)
        {
            ultimo = tmp;
        }

    }

    public void InserirFim(string x)
    {
        Celula nova = new Celula(x);
        ultimo.Prox = nova;
        ultimo = nova;
    }

    public void Inserir(string x, int pos)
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

    public string RemoverInicio()
    {
        if (primeiro == ultimo)
        {
            throw new Exception("Erro!");
        }

        Celula tmp = primeiro;
        primeiro = primeiro.Prox!;

        string elemento = primeiro.Elemento;

        tmp.Prox = null;

        return elemento;
    }

    public string RemoverFim()
    {
        if (primeiro == ultimo)
        {
            throw new Exception("Erro!");
        }

        Celula i;

        for (i = primeiro; i.Prox != ultimo; i = i.Prox!);

        string elemento = ultimo.Elemento;

        ultimo = i;
        ultimo.Prox = null;

        return elemento;
    }

    public string Remover(int pos)
    {
        string elemento;
        int tamanho = Tamanho();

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
    private int quantLista = 0;

    public Lista[] Lista
    {
        get => lista;
        set => lista = value;
    }
    public void Inserir(string p)
    {
        int index = HashASCII(p);

        Lista[index].InserirFim(p);
        quantLista++;
    }
    public bool Pesquisar(string p)
    {
        int index = HashASCII(p);

        for (Celula? i = Lista[index].Primeiro.Prox; i != null; i = i.Prox)
        {
            if(i.Elemento == p)
                return true;
        }
        return false;
    }
    public string? Remover(string p)
    {
        int index = HashASCII(p);
        int tmp = 0;

        for (Celula? i = Lista[index].Primeiro.Prox; i != null; i = i.Prox)
        {   
            if(i.Elemento == p)
            {
                Lista[index].Remover(tmp);
                quantLista--;
                return p;
            }
            tmp++;
        }
        return null;
    }
    public int HashASCII(string p)
    {
        int tmp = 0;
        for (int i = 0; i < p.Length; i++)
        {
            tmp += (int)p[i];
        }
        return tmp % Lista.Length;
    }

    public Hash(int tam)
    {
        lista = new Lista[tam];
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

        test.Inserir("casa");
        test.Inserir("saco");
        test.Inserir("as");
        test.Inserir("saca");
        test.Inserir("caso");

        Console.WriteLine(test.Pesquisar("casa"));
        Console.WriteLine(test.Pesquisar("saco"));
        Console.WriteLine(test.Pesquisar("as"));
        Console.WriteLine(test.Pesquisar("saca"));
        Console.WriteLine(test.Pesquisar("caso"));

        Console.WriteLine(test.Remover("casa"));
        Console.WriteLine(test.Remover("saco"));

        Console.WriteLine(test.Pesquisar("casa"));
        Console.WriteLine(test.Pesquisar("saco"));

        Console.WriteLine(test.Pesquisar("as"));
        Console.WriteLine(test.Pesquisar("saca"));
        Console.WriteLine(test.Pesquisar("caso"));
    }
}
