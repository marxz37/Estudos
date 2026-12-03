# Estudos de C#

Esta pasta reúne atividades introdutórias, listas de exercícios e projetos práticos. Execute os exercícios isolados um por vez; os projetos com vários arquivos têm instruções próprias.

## Trilhas de conteúdo

| Seção | Conteúdo principal | Exercícios |
| --- | --- | ---: |
| [Atividades iniciais](atividades-iniciais/) | Sintaxe, operadores, entrada e saída, condicionais e laços | 36 |
| [ATP — Lista 01](listas/ATP/lista-01/) | Fundamentos, variáveis e cálculos | 13 |
| [ATP — Lista 02](listas/ATP/lista-02/) | Estruturas condicionais e `switch` | 15 |
| [ATP — Lista 03](listas/ATP/lista-03/) | Estruturas de repetição | 10 |
| [ATP — Lista 04](listas/ATP/lista-04/) | Repetições, validações e problemas aplicados | 8 |
| [ATP — Lista 05](listas/ATP/lista-05/) | Vetores e operações com conjuntos de dados | 10 |
| [ATP — Lista 06](listas/ATP/lista-06/) | Matrizes e processamento bidimensional | 9 |
| [ATP — Lista 07](listas/ATP/lista-07/) | Métodos, parâmetros, vetores e matrizes | 13 |
| [ATP — Lista 08](listas/ATP/lista-08/) | Strings, processamento de texto e CSV | 11 |
| [Jogo do Rato](projetos/jogo-do-rato/) | Labirinto aleatório, busca em largura e movimentação no console | 1 projeto |
| [Sistema Logístico](projetos/sistema-logistico/) | Catálogo, estoque, fila de despacho e rotas de entrega | 1 projeto em dupla |

## Estruturas de dados

| Tema | Exercícios e materiais |
| --- | --- |
| [Árvore binária](listas/estruturas-de-dados/arvore-binaria/) | No [exercício 01](listas/estruturas-de-dados/arvore-binaria/Exercicio01.cs), a solução percorre a árvore recursivamente para contar folhas e nós internos separadamente. A pasta também tem os exercícios 03 a 09 e o [desenho do exercício 10](listas/estruturas-de-dados/arvore-binaria/Exercicio10_Desenho.txt). |
| [Aula prática 13 — Árvore AVL](listas/estruturas-de-dados/aula-13-avl/) | Exercícios 01 a 06 e o programa de estudo [`arvoreAVL.cs`](listas/estruturas-de-dados/aula-13-avl/arvoreAVL.cs). |
| [Aula prática 14 — Tabela hash](listas/estruturas-de-dados/aula-14-hash/) | Exercícios 01 a 06 em C# e [saída passo a passo do exercício 07](listas/estruturas-de-dados/aula-14-hash/Exercicio07.txt). |

## Complexidade e ordenação

| Exercício | Objetivo e solução |
| --- | --- |
| [Contagem de operações](listas/complexidade/ContagemDeOperacoes.cs) | Representar `5n + 4n³` em código: um laço soma cinco operações por iteração, e três laços aninhados somam quatro por combinação. |
| [Experimento com seleção](listas/ordenacao/SelecaoOrdenada.cs) | Medir comparações, movimentações e tempo do Selection Sort em vetores aleatórios, ordenados e inversamente ordenados. O programa usa 1.000 elementos e registra dez rodadas por tipo de entrada. |
| [Comparação de ordenações](listas/ordenacao/CompararOrdenacoes.cs) | Comparar Heap Sort, Quick Sort e Merge Sort com os mesmos tipos de entrada, até 500 mil elementos. A solução mede dez rodadas por combinação, verifica se os vetores ficaram ordenados e gera arquivos de resultados e amostras localmente. |

O [estudo de ordenação simples](listas/Ordena%C3%A7%C3%A3o%20Simples/Exercicio01.cs), já presente no repositório, compara seleção, bolha e inserção. Execute os experimentos em um diretório de trabalho separado para não sobrescrever arquivos de resultados de outra execução.

## Projetos práticos

### Jogo do Rato

O arquivo [`JogoDoRato.cs`](projetos/jogo-do-rato/JogoDoRato.cs) gera um labirinto aleatório, valida se existe um caminho entre a entrada e a saída e acompanha a movimentação de um rato pelo cenário no console.

### Sistema Logístico

Trabalho final de Estrutura de Dados em dupla com Luiz Fernando. A aplicação de console integra catálogo e estoque, pedidos e rotas de entrega. Consulte o [README do projeto](projetos/sistema-logistico/README.md) para ver as estruturas usadas e como rodar com o .NET 10.

## Como executar um exercício

Com o SDK do .NET 10 ou mais recente, execute um arquivo `.cs` diretamente. A partir da raiz do repositório, por exemplo:

```sh
dotnet run --file csharp/listas/estruturas-de-dados/aula-14-hash/Exercicio01.cs
```

Se o seu SDK não aceitar `--file`, crie um projeto de console separado:

1. crie um projeto de console com `dotnet new console`;
2. substitua o conteúdo do `Program.cs` pelo código do exercício escolhido;
3. execute o projeto com `dotnet run`.

Os arquivos `.txt` são materiais de apoio e podem ser abertos em qualquer editor de texto.
