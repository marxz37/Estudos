using System;

namespace NoAvl
{
    public class No
    {
        public string categoria;
        public Produto[] produtos;
        public int quantidade;

        public No esq, dir;
        public int nivel;

        public No(Produto produto)
        {
            categoria = produto.Categoria;
            produtos = new Produto[30];
            quantidade = 0;

            esq = null;
            dir = null;
            nivel = 1;

            InserirProduto(produto);
        }

        public void InserirProduto(Produto produto)
        {
            if (quantidade == produtos.Length)
            {
                ExpandirArray();
            }

            produtos[quantidade] = produto;
            quantidade++;
        }

        private void ExpandirArray()
        {
            Produto[] novo = new Produto[produtos.Length * 2];

            for (int i = 0; i < quantidade; i++)
            {
                novo[i] = produtos[i];
            }

            produtos = novo;
        }

        public void SetNivel()
        {
            nivel = 1 + Math.Max(GetNivel(esq), GetNivel(dir));
        }

        public static int GetNivel(No no)
        {
            if (no == null)
            {
                return 0;
            }
            return no.nivel;
        }
    }
}
