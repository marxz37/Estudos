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
    private Celula primeiro = new Celula(0);
    private Celula ultimo;

    public int Quantidade { get; private set; }

    public Lista()
    {
        ultimo = primeiro;
    }

    public void InserirFim(int num)
    {
        Celula nova = new Celula(num);
        ultimo.Prox = nova;
        ultimo = nova;
        Quantidade++;
    }

    public bool Pesquisar(int num)
    {
        for (Celula? i = primeiro.Prox; i != null; i = i.Prox)
        {
            if (i.Elemento == num)
                return true;
        }
        return false;
    }

    public void Mostrar()
    {
        for (Celula? i = primeiro.Prox; i != null; i = i.Prox)
        {
            Console.Write("[" + i.Elemento + "] -> ");
        }
        Console.WriteLine("fim");
    }
}

class Hash
{
    private Lista[] tabela;
    private int[] reserva;
    private int quantReserva;

    public Hash(int tamanho, int tamanhoReserva)
    {
        tabela = new Lista[tamanho];
        reserva = new int[tamanhoReserva];

        for (int i = 0; i < tabela.Length; i++)
        {
            tabela[i] = new Lista();
        }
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

        int index = HashCalculo(num);

        if (tabela[index].Quantidade < 3)
        {
            tabela[index].InserirFim(num);
        }
        else if (quantReserva < reserva.Length)
        {
            reserva[quantReserva] = num;
            quantReserva++;
        }
        else
        {
            Console.WriteLine("Área de reserva cheia!");
        }
    }

    public bool Pesquisar(int num)
    {
        int index = HashCalculo(num);
        if (tabela[index].Pesquisar(num))
            return true;

        for (int i = 0; i < quantReserva; i++)
        {
            if (reserva[i] == num)
                return true;
        }
        return false;
    }

    public void Mostrar()
    {
        for (int i = 0; i < tabela.Length; i++)
        {
            Console.Write(i + ": ");
            tabela[i].Mostrar();
        }

        Console.Write("Reserva: ");
        for (int i = 0; i < quantReserva; i++)
        {
            Console.Write("[" + reserva[i] + "] ");
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Hash test = new Hash(10, 3);
        int[] valores = { 10, 20, 30, 40, 50, 60 };

        foreach (int num in valores)
        {
            test.Inserir(num);
        }

        test.Mostrar();
        Console.WriteLine("30 na tabela: " + test.Pesquisar(30));
        Console.WriteLine("60 na tabela: " + test.Pesquisar(60));
    }
}
