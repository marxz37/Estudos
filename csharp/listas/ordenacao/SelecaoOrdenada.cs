using System;
using System.Diagnostics;
using System.IO;

class Program
{
    private const string NomeArquivo = "resultados_ordenacao.txt";

    static void Main()
    {
        Random rnd = new Random();
        int tamanho = 1000;

        File.WriteAllText(NomeArquivo, $"--- RELATÓRIO DE EXPERIMENTOS ({DateTime.Now}) ---\n\n");

        Console.WriteLine($"Iniciando os testes para {tamanho} elementos...");

        int[] vetorOriginal = new int[tamanho];

        for (int i = 0; i < tamanho; i++)
        {
            vetorOriginal[i] = rnd.Next(0, 100000);
        }

        for (int rodada = 1; rodada <= 10; rodada++)
        {
            int[] vetAleatorio = (int[])vetorOriginal.Clone();
            double[] metricasAleatorio = SelecaoOrdenada(vetAleatorio, tamanho);
            SalvarResultado(tamanho, "Aleatório", rodada, metricasAleatorio);

            int[] vetOrdenado = (int[])vetorOriginal.Clone();
            Array.Sort(vetOrdenado);
            double[] metricasOrdenado = SelecaoOrdenada(vetOrdenado, tamanho);
            SalvarResultado(tamanho, "Ordenado", rodada, metricasOrdenado);

            int[] vetInverso = (int[])vetOrdenado.Clone();
            InverterVetor(vetInverso, tamanho);
            double[] metricasInverso = SelecaoOrdenada(vetInverso, tamanho);
            SalvarResultado(tamanho, "Inversamente Ordenado", rodada, metricasInverso);
        }

        Console.WriteLine($"\nPronto! Os testes de 1000 elementos foram salvos em: '{NomeArquivo}'");
    }

    static double[] SelecaoOrdenada(int[] array, int n)
    {
        double[] metricas = new double[3];
        long mov = 0;
        long comp = 0;

        Stopwatch stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < (n - 1); i++)
        {
            int menor = i;

            for (int j = (i + 1); j < n; j++)
            {
                comp++;

                if (array[menor] > array[j])
                {
                    menor = j;
                }
            }

            int temp = array[menor];
            array[menor] = array[i];
            array[i] = temp;

            mov += 3;
        }

        stopwatch.Stop();

        metricas[0] = mov;
        metricas[1] = comp;
        metricas[2] = stopwatch.Elapsed.TotalMilliseconds;

        return metricas;
    }

    static void InverterVetor(int[] vetor, int n)
    {
        int inicio = 0;
        int fim = n - 1;

        while (inicio < fim)
        {
            int temp = vetor[inicio];
            vetor[inicio] = vetor[fim];
            vetor[fim] = temp;

            inicio++;
            fim--;
        }
    }

    static void SalvarResultado(int tamanho, string tipo, int rodada, double[] metricas)
    {
        string linha = $"Tamanho: {tamanho,-6} | Tipo: {tipo,-22} | Rodada: {rodada,-2} | " +
                       $"Comp: {metricas[1],-11} | Mov: {metricas[0],-11} | Tempo: {metricas[2]:F4} ms";

        Console.WriteLine(linha);
        File.AppendAllText(NomeArquivo, linha + Environment.NewLine);
    }
}