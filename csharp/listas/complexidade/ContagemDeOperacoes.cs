using System;

class Program
{
    // a) 5n + 4n³
    static void QuestaoA(int num)
    {
        int contador = 0;

        // 5n
        for (int i = 0; i < num; i++)
        {
            contador++;
            contador++;
            contador++;
            contador++;
            contador++;
        }

        // 4n³
        for (int i = 0; i < num; i++)
        {
            for (int j = 0; j < num; j++)
            {
                for (int k = 0; k < num; k++)
                {
                    contador++;
                    contador++;
                    contador++;
                    contador++;
                }
            }
        }

        Console.WriteLine("A) " + contador);
    }

    static void Main(string[] args)
    {
        int n = 3;
        QuestaoA(n);
    }
}
