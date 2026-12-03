using System;
using NoAvl;

public class AVL
{
    public No raiz;

    public AVL()
    {
        raiz = null;
    }
    public No Pesquisar(string categoria)
    {
        return Pesquisar(categoria, raiz);
    }

    private No Pesquisar(string categoria, No no)
    {
        if (no == null)
            return null;

        int comparacao = categoria.CompareTo(no.categoria);

        if (comparacao == 0)
            return no;

        else if (comparacao < 0)
            return Pesquisar(categoria, no.esq);

        else
            return Pesquisar(categoria, no.dir);
    }

    public void Inserir(Produto produto)
    {
        raiz = Inserir(produto, raiz);
    }

    private No Inserir(Produto produto, No no)
    {
        if (no == null)
        {
            return new No(produto);
        }

        int comparacao = produto.Categoria.CompareTo(no.categoria);

        if (comparacao < 0)
        {
            no.esq = Inserir(produto, no.esq);
        }
        else if (comparacao > 0)
        {
            no.dir = Inserir(produto, no.dir);
        }
        else
        {
            no.InserirProduto(produto);
            return no;
        }

        return Balancear(no);
    }

    public No Balancear(No no)
    {
        int fator = No.GetNivel(no.dir) - No.GetNivel(no.esq);

        if (Math.Abs(fator) <= 1)
        {
            no.SetNivel();
        }
        else if (fator == 2)
        {
            if (no.dir == null)
                throw new InvalidOperationException("Filho direito ausente no balanceamento.");

            int fatorFilhoDir =
                No.GetNivel(no.dir.dir) -
                No.GetNivel(no.dir.esq);

            if (fatorFilhoDir == -1)
            {
                no.dir = RotacionarDir(no.dir);
            }

            no = RotacionarEsq(no);
        }
        else if (fator == -2)
        {
            if (no.esq == null)
                throw new InvalidOperationException("Filho esquerdo ausente no balanceamento.");

            int fatorFilhoEsq =
                No.GetNivel(no.esq.dir) -
                No.GetNivel(no.esq.esq);

            if (fatorFilhoEsq == 1)
            {
                no.esq = RotacionarEsq(no.esq);
            }

            no = RotacionarDir(no);
        }
        else
        {
            throw new Exception(
                "Fator de balanceamento inválido: " + fator
            );
        }

        return no;
    }

    public No RotacionarDir(No no)
    {
        No noEsq = no.esq;
        if (noEsq == null)
        {
            throw new InvalidOperationException("Rotação à direita exige filho esquerdo.");
        }
        No noEsqDir = noEsq.dir;

        noEsq.dir = no;
        no.esq = noEsqDir;

        no.SetNivel();
        noEsq.SetNivel();

        return noEsq;
    }

    public No RotacionarEsq(No no)
    {
        No noDir = no.dir;
        if (noDir == null)
        {
            throw new InvalidOperationException("Rotação à esquerda exige filho direito.");
        }
        No noDirEsq = noDir.esq;

        noDir.esq = no;
        no.dir = noDirEsq;

        no.SetNivel();
        noDir.SetNivel();

        return noDir;
    }

    public void CaminharCentral()
    {
        CaminharCentral(raiz);
    }

    private void CaminharCentral(No no)
    {
        if (no != null)
        {
            CaminharCentral(no.esq);

            Console.WriteLine(
                no.categoria + " - " + no.quantidade + " produtos"
            );

            CaminharCentral(no.dir);
        }
    }
}
