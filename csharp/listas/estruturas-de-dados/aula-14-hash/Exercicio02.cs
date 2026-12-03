using System;
class Hash
{
    private int[] lista;
    private int NULO;
    private int quantLista = 0;

    public int[] Lista
    {
        get => lista;
        set => lista = value;
    }
    public void Inserir(int num)
    {
        if (num == NULO)
        {
            Console.WriteLine("Valor inválido!");
            return;
        }

        if (quantLista == Lista.Length)
        {
            Console.WriteLine("Lista cheia!");
            return;
        }

        int index = HashCalculo(num);

        if (Lista[index] == NULO)
        {
            Lista[index] = num;
            quantLista++;
        }
        else
        {
            int indexReHash = ReHashCalculo(num);

            if (Lista[indexReHash] == NULO)
            {
                Lista[indexReHash] = num;
                quantLista++;
            }
            else
            {
                Console.WriteLine("Não foi possível inserir!");
            }
        }
    }
    public bool Pesquisar(int num)
    {
        if (num == NULO)
            return false;

        int index = HashCalculo(num);

        if(Lista[index] == num)
            return true;
        else
        {
            int indexReHash = ReHashCalculo(num);

            if(Lista[indexReHash] == num)
            {
                return true;
            }
            return false;
        }
    }
    public int Remover(int num)
    {
        if (num == NULO)
            return NULO;

        int index = HashCalculo(num);

        if(Lista[index] == num)
        {
            Lista[index] = NULO;
            quantLista--;
            return num;
        }
        else
        {
            int indexReHash = ReHashCalculo(num);

            if(Lista[indexReHash] == num)
            {
                Lista[indexReHash] = NULO;
                quantLista--;
                return num;
            }
            else
                return NULO;
        }
    }
    public int HashCalculo(int num)
    {
        int index = num % Lista.Length;
        return index < 0 ? index + Lista.Length : index;
    }
    public int ReHashCalculo(int num)
    {
        return (HashCalculo(num) + 1) % Lista.Length;
    }

    public Hash(int tam)
    {
        lista = new int[tam];
        NULO = -1;
        for (int i = 0; i < Lista.Length; i++)
        {
            Lista[i] = NULO;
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

        Console.WriteLine(test.Pesquisar(5));
        Console.WriteLine(test.Pesquisar(15));
        Console.WriteLine(test.Pesquisar(25));

        Console.WriteLine(test.Remover(5));
        Console.WriteLine(test.Pesquisar(15));

        test.Inserir(25);

        Console.WriteLine(test.Pesquisar(25));
        Console.WriteLine(test.Remover(15));
        Console.WriteLine(test.Pesquisar(15));
        Console.WriteLine(test.Pesquisar(-1));
    }
}
