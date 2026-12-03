using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;

class Program
{
    const string ArquivoResultados = "resultados_ordenacao.txt";
    const string ArquivoMedias = "medias_ordenacao.txt";
    const string ArquivoTabela = "tabela_relatorio.csv";
    const int LimiteAmostra = 10000;

    static void Main()
    {
        int[] tamanhos = { 1000, 10000, 50000, 100000, 500000 };

        string[] metodos = { "HeapSort", "QuickSort", "MergeSort" };

        string[] tipos = {
            "Aleatorio",
            "Ordenado",
            "Inversamente ordenado"
        };

        Random rnd = new Random(12345);
        CultureInfo br = new CultureInfo("pt-BR");

        Console.Write("Mostrar os vetores antes e depois? (s/n): ");
        bool mostrar = (Console.ReadLine() ?? "").Trim().ToLowerInvariant() == "s";

        File.WriteAllText(
            ArquivoResultados,
            "Metodo;Tamanho;Tipo;Rodada;Comparacoes;Movimentacoes;Tempo_ms"
            + Environment.NewLine
        );

        File.WriteAllText(
            ArquivoMedias,
            "MEDIAS DAS 10 RODADAS" + Environment.NewLine
        );

        File.WriteAllText(
            ArquivoTabela,
            "Metodo;Tamanho;Tipo;Tempo_medio_ms;Comparacoes_medias;Movimentacoes_medias"
            + Environment.NewLine
        );

        foreach (int tamanho in tamanhos)
        {
            Console.WriteLine();
            Console.WriteLine("==============================================");
            Console.WriteLine("INICIANDO TESTES COM " + tamanho + " ELEMENTOS");
            Console.WriteLine("==============================================");

            int[] aleatorio = new int[tamanho];

            for (int i = 0; i < tamanho; i++)
                aleatorio[i] = rnd.Next(0, 100000);

            int[] ordenado = (int[])aleatorio.Clone();
            Array.Sort(ordenado);

            int[] inverso = (int[])ordenado.Clone();
            Array.Reverse(inverso);

            int[][] entradas = { aleatorio, ordenado, inverso };

            string arquivoMov = "movimentacoes_" + tamanho + ".txt";

            File.WriteAllText(
                arquivoMov,
                "AMOSTRAS: primeiras " + LimiteAmostra +
                " movimentacoes por combinacao (metodo/tipo)." + Environment.NewLine +
                "A amostra e obtida em uma execucao extra e nao altera as medias." +
                Environment.NewLine + Environment.NewLine
            );

            for (int m = 0; m < metodos.Length; m++)
            {
                for (int t = 0; t < tipos.Length; t++)
                {
                    double somaTempo = 0;
                    double somaComp = 0;
                    double somaMov = 0;

                    for (int rodada = 1; rodada <= 10; rodada++)
                    {
                        int[] vetor = (int[])entradas[t].Clone();

                        if (mostrar)
                            Console.WriteLine("Antes: " + string.Join(", ", vetor));

                        double[] resultado = Ordenar(m, vetor, null);

                        if (mostrar)
                            Console.WriteLine("Depois: " + string.Join(", ", vetor));

                        for (int i = 1; i < tamanho; i++)
                        {
                            if (vetor[i] < vetor[i - 1])
                                throw new Exception(
                                    "Erro na ordenacao: " + metodos[m] +
                                    ", tamanho " + tamanho +
                                    ", tipo " + tipos[t]
                                );
                        }

                        somaMov += resultado[0];
                        somaComp += resultado[1];
                        somaTempo += resultado[2];

                        string linha =
                            metodos[m] + ";" +
                            tamanho + ";" +
                            tipos[t] + ";" +
                            rodada + ";" +
                            resultado[1].ToString("F0", CultureInfo.InvariantCulture) + ";" +
                            resultado[0].ToString("F0", CultureInfo.InvariantCulture) + ";" +
                            resultado[2].ToString("F6", CultureInfo.InvariantCulture);

                        File.AppendAllText(
                            ArquivoResultados,
                            linha + Environment.NewLine
                        );

                        Console.WriteLine(
                            metodos[m] + " | " +
                            tamanho + " | " +
                            tipos[t] + " | Rodada " +
                            rodada + "/10 | Comparacoes: " +
                            resultado[1].ToString("N0", br) +
                            " | Movimentacoes: " +
                            resultado[0].ToString("N0", br) +
                            " | Tempo: " +
                            resultado[2].ToString("F4", br) + " ms"
                        );
                    }

                    double mediaTempo = somaTempo / 10.0;
                    double mediaComp = somaComp / 10.0;
                    double mediaMov = somaMov / 10.0;

                    File.AppendAllText(
                        ArquivoMedias,
                        "Metodo: " + metodos[m] +
                        " | Tamanho: " + tamanho +
                        " | Tipo: " + tipos[t] + Environment.NewLine +
                        "Tempo medio: " +
                        mediaTempo.ToString("F6", br) + " ms | " +
                        "Comparacoes medias: " +
                        mediaComp.ToString("F2", br) + " | " +
                        "Movimentacoes medias: " +
                        mediaMov.ToString("F2", br) +
                        Environment.NewLine + Environment.NewLine
                    );

                    File.AppendAllText(
                        ArquivoTabela,
                        metodos[m] + ";" +
                        tamanho + ";" +
                        tipos[t] + ";" +
                        mediaTempo.ToString("F6", br) + ";" +
                        mediaComp.ToString("F2", br) + ";" +
                        mediaMov.ToString("F2", br) +
                        Environment.NewLine
                    );

                    int[] copia = (int[])entradas[t].Clone();
                    List<int> amostraRelatorio = new List<int>();
                    Ordenar(m, copia, amostraRelatorio);

                    using (StreamWriter arquivo = new StreamWriter(arquivoMov, true))
                    {
                        arquivo.WriteLine(
                            "METODO: " + metodos[m] +
                            " | TIPO: " + tipos[t]
                        );

                        arquivo.WriteLine(
                            "TAMANHO: " + tamanho +
                            " | MOVIMENTACOES MEDIAS: " +
                            mediaMov.ToString("F0", br)
                        );

                        arquivo.WriteLine(
                            "MOVIMENTACOES REGISTRADAS NA AMOSTRA: " +
                            Math.Min(LimiteAmostra, amostraRelatorio.Count)
                        );

                        arquivo.WriteLine("Numero;Valor movimentado");

                        for (int i = 0;
                            i < amostraRelatorio.Count && i < LimiteAmostra;
                            i++)
                        {
                            arquivo.WriteLine(
                                (i + 1) + ";" + amostraRelatorio[i]
                            );
                        }

                        arquivo.WriteLine("FIM DA AMOSTRA");
                        arquivo.WriteLine();
                    }

                    Console.WriteLine(
                        "MEDIA | " + metodos[m] +
                        " | " + tamanho +
                        " | " + tipos[t] +
                        " | Comparacoes: " + mediaComp.ToString("N2", br) +
                        " | Movimentacoes: " + mediaMov.ToString("N2", br) +
                        " | Tempo: " + mediaTempo.ToString("F6", br) + " ms"
                    );
                }
            }
        }

        Console.WriteLine();
        Console.WriteLine("Concluido! Arquivos gerados:");
        Console.WriteLine("- " + ArquivoResultados);
        Console.WriteLine("- " + ArquivoMedias);
        Console.WriteLine("- " + ArquivoTabela);
        Console.WriteLine("- movimentacoes_<tamanho>.txt (amostras limitadas)");
    }

    static double[] Ordenar(int metodo, int[] vetor, List<int> amostra)
    {
        long mov = 0;
        long comp = 0;

        Stopwatch relogio = Stopwatch.StartNew();

        if (metodo == 0)
            HeapSort(vetor, ref mov, ref comp, amostra);
        else if (metodo == 1)
            QuickSort(vetor, 0, vetor.Length - 1, ref mov, ref comp, amostra);
        else
            MergeSort(vetor, 0, vetor.Length - 1, ref mov, ref comp, amostra);

        relogio.Stop();

        return new double[]
        {
            mov,
            comp,
            relogio.Elapsed.TotalMilliseconds
        };
    }

    static void Registrar(int valor, ref long mov, List<int> amostra)
    {
        mov++;

        if (amostra != null && amostra.Count < LimiteAmostra)
            amostra.Add(valor);
    }

    static void Trocar(
        int[] vetor,
        int i,
        int j,
        ref long mov,
        List<int> amostra)
    {
        if (i == j)
            return;

        int aux = vetor[i];
        Registrar(aux, ref mov, amostra);

        vetor[i] = vetor[j];
        Registrar(vetor[i], ref mov, amostra);

        vetor[j] = aux;
        Registrar(vetor[j], ref mov, amostra);
    }


    static void HeapSort(
        int[] vetor,
        ref long mov,
        ref long comp,
        List<int> amostra)
    {
        int n = vetor.Length;

        for (int i = n / 2 - 1; i >= 0; i--)
            Heapify(vetor, n, i, ref mov, ref comp, amostra);

        for (int i = n - 1; i > 0; i--)
        {
            Trocar(vetor, 0, i, ref mov, amostra);
            Heapify(vetor, i, 0, ref mov, ref comp, amostra);
        }
    }

    static void Heapify(
        int[] vetor,
        int n,
        int raiz,
        ref long mov,
        ref long comp,
        List<int> amostra)
    {
        int maior = raiz;
        int esquerda = 2 * raiz + 1;
        int direita = 2 * raiz + 2;

        if (esquerda < n)
        {
            comp++;
            if (vetor[esquerda] > vetor[maior])
                maior = esquerda;
        }

        if (direita < n)
        {
            comp++;
            if (vetor[direita] > vetor[maior])
                maior = direita;
        }

        if (maior != raiz)
        {
            Trocar(vetor, raiz, maior, ref mov, amostra);
            Heapify(vetor, n, maior, ref mov, ref comp, amostra);
        }
    }


    static void QuickSort(
        int[] vetor,
        int esq,
        int dir,
        ref long mov,
        ref long comp,
        List<int> amostra)
    {
        int i = esq;
        int j = dir;

        if (esq >= dir)
            return;

        int pivo = vetor[esq + (dir - esq) / 2];
        Registrar(pivo, ref mov, amostra);

        while (i <= j)
        {
            while (i <= dir)
            {
                comp++;
                if (vetor[i] < pivo)
                    i++;
                else
                    break;
            }

            while (j >= esq)
            {
                comp++;
                if (vetor[j] > pivo)
                    j--;
                else
                    break;
            }

            if (i <= j)
            {
                Trocar(vetor, i, j, ref mov, amostra);
                i++;
                j--;
            }
        }

        if (esq < j)
            QuickSort(vetor, esq, j, ref mov, ref comp, amostra);

        if (i < dir)
            QuickSort(vetor, i, dir, ref mov, ref comp, amostra);
    }


    static void MergeSort(
        int[] vetor,
        int esq,
        int dir,
        ref long mov,
        ref long comp,
        List<int> amostra)
    {
        if (esq >= dir)
            return;

        int meio = esq + (dir - esq) / 2;

        MergeSort(vetor, esq, meio, ref mov, ref comp, amostra);
        MergeSort(vetor, meio + 1, dir, ref mov, ref comp, amostra);

        Intercala(vetor, esq, meio, dir, ref mov, ref comp, amostra);
    }

    static void Intercala(
        int[] vetor,
        int esq,
        int meio,
        int dir,
        ref long mov,
        ref long comp,
        List<int> amostra)
    {
        int n1 = meio - esq + 1;
        int n2 = dir - meio;

        int[] esquerda = new int[n1];
        int[] direita = new int[n2];

        for (int i = 0; i < n1; i++)
        {
            esquerda[i] = vetor[esq + i];
            Registrar(esquerda[i], ref mov, amostra);
        }

        for (int j = 0; j < n2; j++)
        {
            direita[j] = vetor[meio + 1 + j];
            Registrar(direita[j], ref mov, amostra);
        }

        int cont1 = 0;
        int cont2 = 0;
        int k = esq;

        while (cont1 < n1 && cont2 < n2)
        {
            comp++;

            if (esquerda[cont1] <= direita[cont2])
            {
                vetor[k] = esquerda[cont1];
                cont1++;
            }
            else
            {
                vetor[k] = direita[cont2];
                cont2++;
            }

            Registrar(vetor[k], ref mov, amostra);
            k++;
        }

        while (cont1 < n1)
        {
            vetor[k] = esquerda[cont1];
            Registrar(vetor[k], ref mov, amostra);
            cont1++;
            k++;
        }

        while (cont2 < n2)
        {
            vetor[k] = direita[cont2];
            Registrar(vetor[k], ref mov, amostra);
            cont2++;
            k++;
        }
    }
}
