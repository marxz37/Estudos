using System;
class Hash
{
    private int[] lista;
    private int quantReserva = 0;
    private int areaR;
    private int NULO;
    private int quantLista = 0;

    public int[] Lista
    {
        get => lista;
        set => lista = value;
    }
    public int AreaR
    {
        get => areaR;
        set => areaR = value;
    }
    public void Inserir(int num)
    {
        if (num == NULO)
        {
            Console.WriteLine("Valor inválido!");
            return;
        }

        if (quantLista == (Lista.Length - AreaR) && quantReserva == AreaR)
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
        else if (quantReserva != AreaR)
        {
            for (int i = Lista.Length - AreaR; i < Lista.Length; i++)
            {
                if (Lista[i] == NULO)
                {
                    Lista[i] = num;
                    quantReserva++;
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Área de reserva cheia!");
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
            for (int i = Lista.Length - AreaR; i < Lista.Length; i++)
            {
                if(Lista[i] == num)
                {
                    return true;
                }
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
            for (int i = Lista.Length - AreaR; i < Lista.Length; i++)
            {
                if(Lista[i] == num)
                {
                    Lista[i] = NULO;
                    quantReserva--;
                    return num;
                }
            }
            return NULO;
        }
    }
    public int HashCalculo(int num)
    {
        int tamanho = Lista.Length - AreaR;
        int index = num % tamanho;
        return index < 0 ? index + tamanho : index;
    }

    public Hash(int tam)
    {
        lista = new int[tam];
        AreaR = tam / 3;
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
        test.Inserir(12);
        test.Inserir(19);
        test.Inserir(26);
        test.Inserir(33);

        Console.WriteLine(test.Pesquisar(12));
        Console.WriteLine(test.Pesquisar(33));

        Console.WriteLine(test.Remover(5));
        Console.WriteLine(test.Pesquisar(12));

        Console.WriteLine(test.Remover(19));
        Console.WriteLine(test.Pesquisar(19));

        test.Inserir(40);

        Console.WriteLine(test.Pesquisar(40));
        Console.WriteLine(test.Pesquisar(-1));
    }
}
