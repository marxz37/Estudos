using System;

class No
{
    private int elemento;
    private No esq;
    private No dir;
    private int nivel;

    public int Elemento
    {
        get => elemento;
        set => elemento = value;
    }
    public No Esq
    {
        get => esq;
        set => esq = value;
    }
    public No Dir
    {
        get => dir;
        set => dir = value;
    }

    public No(int elemento)
    {
        this.elemento = elemento;
        this.esq = null;
        this.dir = null;
        nivel = 1;
    }
    public No(int elemento, No esq, No dir, int nivel)
    {
        this.elemento = elemento;
        this.esq = esq;
        this.dir = dir;
        this.nivel = nivel;
    }

    public void SetNivel()
    {
        nivel = 1 + Math.Max(GetNivel(Esq), GetNivel(Dir));
    }

    public int GetNivel(No no)
    {
        return (no == null) ? 0 : no.nivel;
    }
}

class ArvoreBinaria
{
    private No raiz;

    public No Raiz
    {
        get => raiz;
        set => raiz = value;
    }

    public ArvoreBinaria()
    {
        Raiz = null;
    }

    public void Inserir(int num)
    {
        Raiz = Inserir(Raiz,num);
        Mostrar(Raiz);
    }
    private No Inserir(No i, int num)
    {
        if (i == null)
        {
            i = new No(num);
            Console.WriteLine("Inserindo o número: " + num);
        }
        else if (num < i.Elemento)
        {
            i.Esq = Inserir(i.Esq, num);
        }
        else if (num > i.Elemento)
        {
            i.Dir = Inserir(i.Dir, num);
        }
        else
        {
            Console.WriteLine("Não é permitido número repetido/igual!");
        }
        
        Console.WriteLine("Total de rotações necessárias: " + RotacaoIndicador(i));
        return Balancear(i);
    }
    public void Mostrar(No i, int espaco = 0)
    {
        if (i == null) 
            return; 

        Mostrar(i.Esq, espaco+4); 

        Console.WriteLine(new string(' ', espaco) + i.Elemento);

        Mostrar(i.Dir, espaco+4);
    }

    private int RotacaoIndicador(No i)
    {
        if(i == null)
            return 0;

        int fator = i.GetNivel(i.Dir) - i.GetNivel(i.Esq);

        if(fator > 1)
        {
            if (i.GetNivel(i.Dir.Dir) - i.GetNivel(i.Dir.Esq) < 0)
            {
                return 2;
            }
            return 1;
        } 
        else if(fator < -1)
        {
            if (i.GetNivel(i.Esq.Dir) - i.GetNivel(i.Esq.Esq) > 0)
            {
                return 2;
            }
            return 1;
        }    
        return 0;
    }

    public bool Pesquisar(int num)
    {
        return Pesquisar(num, Raiz);
    }
    private bool Pesquisar(int num, No i)
    {
        if(i == null)
            return false;
        else if (num < i.Elemento)
            return Pesquisar(num, i.Esq);
        else if (num > i.Elemento)
            return Pesquisar(num, i.Dir);
        else
            return true;
    }

    public void Remover(int num)
    {
        Raiz = Remover(Raiz,num);
    }
    private No Remover(No i, int num)
    {
        if (i == null)
        {
            Console.WriteLine("Não há nenhum elemento para ser removido!");
        }
        else if (num < i.Elemento)
        {
            i.Esq = Remover(i.Esq, num);
        }   
        else if (num > i.Elemento)
        {
            i.Dir = Remover(i.Dir, num);
        }
        else
        {
            if (i.Dir == null)
                i = i.Esq;
            else if (i.Esq == null)
                i = i.Dir;
            else
            {
                i.Esq = Maior(i.Esq,i);
            }
            Console.WriteLine($"O número {num} foi removido!");
        }
        return Balancear(i);
    }
    public No Maior(No i, No raiz)
    {
        if(i.Dir == null)       
        {
            raiz.Elemento = i.Elemento;
            i = i.Esq;
        }
        else
        {
            i.Dir = Maior(i.Dir, raiz);
        }    
        return Balancear(i);
    }
    public string Altura()
    {
        if(Raiz == null)
            return "Raiz vázia!";
        return $"Esquerda: {Raiz.GetNivel(Raiz.Esq)} | Direita: {Raiz.GetNivel(Raiz.Dir)}";
    }
    private int Tamanho()
    {
        if(Raiz == null) return 0;
        return Internos() + Folhas();
    }

    public bool VerificarArvoreAVL()
    {
        return VerificarArvoreAVL(Raiz);
    }
    private bool VerificarArvoreAVL(No i)
    {
        if(i == null)
            return true;

        if(i.GetNivel(i.Esq) > i.GetNivel(i.Dir) + 1)
            return false;
        else if(i.GetNivel(i.Dir) > i.GetNivel(i.Esq) + 1)
            return false;
        else    
            return VerificarArvoreAVL(i.Esq) && VerificarArvoreAVL(i.Dir);
    }
    /*
    O tempo de execução é O(n), pois terá que percorrer em cada nó da ArvoreAVL. Gerando esse tempo linear sendo N os nós da Arvore.
    */
    public int[] ConverterEmListaOrdenadaAVL()
    {
        int[] lista = new int[Tamanho()];
        int j = 0;
        void CaminharCentral(No i)
        {
            if(i != null)
            {
                CaminharCentral(i.Esq);
                lista[j] = i.Elemento;
                j++;
                CaminharCentral(i.Dir);
            }
        }
        CaminharCentral(Raiz);
        return lista;
    }
    
    private No Balancear(No i)
    {
        if(i == null)
            return i;
        
        int fator = i.GetNivel(i.Dir) - i.GetNivel(i.Esq);

        if (Math.Abs(fator) <= 1)
            i.SetNivel();
        else if(fator < -1)
        {
            if(i.GetNivel(i.Esq.Dir) - i.GetNivel(i.Esq.Esq) > 0)
            {
                return RotacaoDuplaDir(i);
            }
            i = RotacionarSimplesDir(i);
        } 
        else if(fator > 1)
        {
            if(i.GetNivel(i.Dir.Dir) - i.GetNivel(i.Dir.Esq) < 0)
            {
                return RotacaoDuplaEsq(i);
            }
            i = RotacionarSimplesEsq(i);
        }

        return i;
    }
    private No RotacionarSimplesDir(No i)
    {
        No tmp = i.Esq;
        No tmpDir = tmp.Dir;

        tmp.Dir = i;
        i.Esq = tmpDir;

        i.SetNivel();
        tmp.SetNivel();

        return tmp;
    }
    private No RotacionarSimplesEsq(No i)
    {
        No tmp = i.Dir;
        No tmpEsq = tmp.Esq;

        tmp.Esq = i;
        i.Dir = tmpEsq;

        i.SetNivel();
        tmp.SetNivel();
        
        return tmp;
    }
    private No RotacaoDuplaEsq(No i)
    {
        i.Dir = RotacionarSimplesDir(i.Dir);
        return RotacionarSimplesEsq(i);
    }
    private No RotacaoDuplaDir(No i)
    {
        i.Esq = RotacionarSimplesEsq(i.Esq);
        return RotacionarSimplesDir(i);
    }

    public void CaminharPre()
    {
        Console.WriteLine("==== Caminhar Pre ====");

        void CaminharPre(No i)
        {
            if(i != null)
            {
                Console.WriteLine(i.Elemento + " ");
                CaminharPre(i.Esq);
                CaminharPre(i.Dir);
            }
        }

        CaminharPre(Raiz);
    }

    public void CaminharPos()
    {
        Console.WriteLine("==== Caminhar Pos ====");

        void CaminharPos(No i)
        {
            if(i != null)
            {
                CaminharPos(i.Esq);
                CaminharPos(i.Dir);
                Console.WriteLine(i.Elemento + " ");
            }
        }

        CaminharPos(Raiz);
    }

    public void CaminharCentral()
    {
        Console.WriteLine("==== Caminhar Central ====");

        void CaminharCentral(No i)
        {
            if(i != null)
            {
                CaminharCentral(i.Esq);
                Console.WriteLine(i.Elemento + " ");
                CaminharCentral(i.Dir);
            }
        }

        CaminharCentral(Raiz);
    }

    public int Folhas()
    {
        int Folhas(No i)
        {
            if(i == null) return 0;

            if(i.Esq == null && i.Dir == null)
                return 1;
            return Folhas(i.Esq) + Folhas(i.Dir);
        }   

        return Folhas(Raiz);
    }

    public int Internos()
    {
        int Internos(No i)
        {
            if(i == null) return 0;

            if(i.Esq != null || i.Dir != null)
                return 1 + Internos(i.Esq) + Internos(i.Dir);
            else
                return 0;
        }
        return Internos(Raiz);
    }

    public string Maior_MenorElemento()
    {
        int Maior(No i, int maior = -1)
        {
            if(i == null) return maior;

            if(i.Elemento > maior)
                maior = i.Elemento;

            maior = Maior(i.Esq, maior);

            maior = Maior(i.Dir, maior);

            return maior;           
        }

        int Menor(No i, int menor = int.MaxValue)
        {
            if(i == null) return menor;

            if(i.Elemento < menor)
                menor = i.Elemento;

            menor = Menor(i.Esq, menor);

            menor = Menor(i.Dir, menor);

            return menor;           
        }
        
        int maior = Maior(Raiz);
        int menor = Menor(Raiz);

        return $"Maior: {maior} | Menor: {menor}";
    }
    public bool CheckAB_Completa()
    {
        return CheckAB_Completa(Raiz);
    }
    private bool CheckAB_Completa(No i)
    {
        if(i == null) return true;

        int altEsq = i.GetNivel(i.Esq);
        int altDir = i.GetNivel(i.Dir);

        if(i.Esq == null && i.Dir != null) return false;

        if(altEsq < altDir || (altEsq - altDir) > 1) return false;

        return CheckAB_Completa(i.Esq) && CheckAB_Completa(i.Dir);
    }

    public int NosIntervalo(int a, int b)
    {
        int min = Math.Min(a, b);
        int max = Math.Max(a, b);
        return NosIntervalo(Raiz,min,max);
    }
    private int NosIntervalo(No i, int a, int b)
    {
        int cont = 0;

        if(i == null) return cont;

        if(i.Elemento >= a && i.Elemento <= b) ++cont;

        return cont + NosIntervalo(i.Esq,a,b) + NosIntervalo(i.Dir,a,b);
    }
}

class Program
{
    static void Main(string[] args)
    {
        ArvoreBinaria arvBi = new ArvoreBinaria();

        arvBi.Inserir(30);
        arvBi.Inserir(20);
        arvBi.Inserir(40);   
        arvBi.Inserir(10);
        arvBi.Inserir(25);
        arvBi.Inserir(35);
        arvBi.Inserir(50);

        /*
        Console.WriteLine(arvBi.Altura());

        int[] tmp = arvBi.CaminharPre();
        int[] tmp1 = arvBi.CaminharCentral();
        int[] tmp2 = arvBi.CaminharPos();

        arvBi.Remover(4);
        int[] tmp3 = arvBi.CaminharPos();
        Console.WriteLine(arvBi.Altura());
        Console.WriteLine(arvBi.Pesquisar(10));
        Console.WriteLine(arvBi.Pesquisar(33));
        Console.WriteLine(arvBi.Pesquisar(4));
        Console.WriteLine(arvBi.Pesquisar(5));
        Console.WriteLine(arvBi.Folhas());
        Console.WriteLine(arvBi.Internos());
        Console.WriteLine(arvBi.Maior_MenorElemento());
        Console.WriteLine(arvBi.CheckAB_Completa());
        Console.WriteLine(arvBi.NosIntervalo(1,5));
        */      
    }
}