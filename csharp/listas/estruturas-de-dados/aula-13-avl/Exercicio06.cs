using System;

class No {
	public int elemento;
	public No esq, dir;
	public int nivel;

	public No(int elemento) {
		this.elemento = elemento;
		this.esq = null;
		this.dir = null;
		nivel = 0;
	}

	public No(int elemento, No esq, No dir, int nivel) {
		this.elemento = elemento;
		this.esq = esq;
		this.dir = dir;
		this.nivel = nivel;
	}

	public void SetNivel() {
		this.nivel = 1 + Math.Max(GetNivel(esq), GetNivel(dir));
	}

	public static int GetNivel(No no) {
		return (no == null) ? 0 : no.nivel;
	}
}

class AVL {
	public No raiz;
	public int rotacoes;

	public AVL() {
		raiz = null;
		rotacoes = 0;
	}

	public bool Pesquisar(int x) {
		return Pesquisar(x, raiz);
	}

	public bool Pesquisar(int x, No i) {
		bool resp;
		if (i == null) {
			resp = false;
		} else if (x == i.elemento) {
			resp = true;
		} else if (x < i.elemento) {
			resp = Pesquisar(x, i.esq);
		} else {
			resp = Pesquisar(x, i.dir);
		}
		return resp;
	}

	public void CaminharCentral() {
		Console.WriteLine("[ ");
		CaminharCentral(raiz);
		Console.WriteLine("]");
	}

	public void CaminharCentral(No i) {
		if (i != null) {
			CaminharCentral(i.esq);
			Console.Write(i.elemento + " ");
			CaminharCentral(i.dir);
		}
	}

	public void CaminharPre() {
		Console.WriteLine("[ ");
		CaminharPre(raiz);
		Console.WriteLine("]");
	}

	public void CaminharPre(No i) {
		if (i != null) {
			Console.Write(i.elemento + "(fator " + (No.GetNivel(i.dir) - No.GetNivel(i.esq)) + ") ");
			CaminharPre(i.esq);
			CaminharPre(i.dir);
		}
	}

	public void CaminharPos() {
		Console.WriteLine("[ ");
		CaminharPos(raiz);
		Console.WriteLine("]");
	}

	public void CaminharPos(No i) {
		if (i != null) {
			CaminharPos(i.esq);
			CaminharPos(i.dir);
			Console.Write(i.elemento + " ");
		}
	}

	public void Inserir(int x){
		raiz = Inserir(x, raiz);
	}

	public No Inserir(int x, No i){
		if (i == null) {
			i = new No(x);
		} else if (x < i.elemento) {
			i.esq = Inserir(x, i.esq);
		} else if (x > i.elemento) {
			i.dir = Inserir(x, i.dir);
		} else {
			throw new Exception("Erro ao inserir!");
		}
		return Balancear(i);
	}

	public void Remover(int x) {
		raiz = Remover(x, raiz);
	}

	public No Remover(int x, No i){
		if (i == null) {
			throw new Exception("Erro ao remover!");
		} else if (x < i.elemento) {
			i.esq = Remover(x, i.esq);
		} else if (x > i.elemento) {
			i.dir = Remover(x, i.dir);

		} else if (i.dir == null) {
			i = i.esq;

		} else if (i.esq == null) {
			i = i.dir;

		} else {
			i.esq = MaiorEsq(i, i.esq);
		}
		return Balancear(i);
	}

	public No MaiorEsq(No i, No j) {

		if (j.dir == null) {
			i.elemento = j.elemento;
			j = j.esq;

		} else {

			j.dir = MaiorEsq(i, j.dir);
		}
		return Balancear(j);
	}

	public No Balancear(No no) {
		if (no != null) {
			int fator = No.GetNivel(no.dir) - No.GetNivel(no.esq);

			if (Math.Abs(fator) <= 1) {
				no.SetNivel();

			} else if (fator == 2) {
				int fatorFilhoDir = No.GetNivel(no.dir.dir) - No.GetNivel(no.dir.esq);

				if (fatorFilhoDir == -1) {
					no.dir = RotacionarDir(no.dir);
				}
				no = RotacionarEsq(no);

			} else if (fator == -2) {
				int fatorFilhoEsq = No.GetNivel(no.esq.dir) - No.GetNivel(no.esq.esq);

				if (fatorFilhoEsq == 1) {
					no.esq = RotacionarEsq(no.esq);
				}
				no = RotacionarDir(no);
			} else {
				throw new Exception(
						"Erro no No(" + no.elemento + ") com fator de balanceamento (" + fator + ") invalido!");
			}
		}
		return no;
	}

	public No RotacionarDir(No no) {
		rotacoes++;
		Console.WriteLine("Rotacionar DIR(" + no.elemento + ")");
		No noEsq = no.esq;
		No noEsqDir = noEsq.dir;

		noEsq.dir = no;
		no.esq = noEsqDir;
		no.SetNivel();
		noEsq.SetNivel();

		return noEsq;
	}

	public No RotacionarEsq(No no) {
		rotacoes++;
		Console.WriteLine("Rotacionar ESQ(" + no.elemento + ")");
		No noDir = no.dir;
		No noDirEsq = noDir.esq;

		noDir.esq = no;
		no.dir = noDirEsq;

		no.SetNivel();
		noDir.SetNivel();
		return noDir;
	}

	public void Desenhar() {
		Desenhar(raiz, "", "");
	}

	public void Desenhar(No i, string espaco, string lado) {
		if (i != null) {
			Console.WriteLine(espaco + lado + i.elemento);
			if (i.esq != null) {
				Desenhar(i.esq, espaco + "    ", "E-- ");
			}
			if (i.dir != null) {
				Desenhar(i.dir, espaco + "    ", "D-- ");
			}
		}
	}

	public void MostrarRotacoes(int antes) {
		if (rotacoes == antes) {
			Console.WriteLine("Nenhuma rotacao.");
		} else {
			Console.WriteLine("Rotacoes: " + (rotacoes - antes));
		}
	}
}

class Program {
	public static void Main(String[] args) {
		AVL avl = new AVL();
		int[] array = {43,24,66,23,36,55,99,16,53,76,101,71};

		for (int i = 0; i < array.Length; i++) {
			avl.Inserir(array[i]);
		}

		Console.WriteLine("Arvore inicial:");
		avl.Desenhar();
		Console.WriteLine();

		int[] inserir = {107,20};
		int[] remover = {99,36};

		for (int i = 0; i < inserir.Length; i++) {
			Console.WriteLine("Inserindo -> " + inserir[i]);
			int antes = avl.rotacoes;
			avl.Inserir(inserir[i]);
			avl.MostrarRotacoes(antes);
			avl.Desenhar();
			Console.WriteLine();
		}

		for (int i = 0; i < remover.Length; i++) {
			Console.WriteLine("Removendo -> " + remover[i]);
			int antes = avl.rotacoes;
			avl.Remover(remover[i]);
			avl.MostrarRotacoes(antes);
			avl.Desenhar();
			Console.WriteLine();
		}
	}
}
