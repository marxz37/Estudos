using System;

class Program
{
    static void Main()
    {
        try
        {
            MenuLogistica menu = new MenuLogistica(new CatalogoProdutos());
            menu.Executar();
        }
        catch (Exception erro)
        {
            Console.WriteLine(erro.Message);
        }
    }
}
