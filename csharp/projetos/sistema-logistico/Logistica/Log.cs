using System;
using System.IO;

class Log
{
    public static void Registrar(string operacao)
    {
        try
        {
            using (StreamWriter arquivo = new StreamWriter("log_logistica.txt", true))
            {
                arquivo.WriteLine(DateTime.Now + " - " + operacao);
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Não foi possível gravar em log_logistica.txt.");
        }
    }
}
