# Sistema Logístico em C#

Trabalho final de Estrutura de Dados da PUC Minas, desenvolvido em dupla por [Marx Bento](https://github.com/marxz37) e [Luiz Fernando](https://github.com/euluizsalomao). O projeto simula, pelo console, o fluxo entre catálogo, estoque, criação de pedidos, despacho e entrega.

Esta cópia preserva o código e o catálogo do [repositório original](https://github.com/euluizsalomao/sistema-logistico-CS), na revisão [`9aeab09`](https://github.com/euluizsalomao/sistema-logistico-CS/commit/9aeab091dfb2b371fd1d58b668b4ba21a34c6d0e).

## Como a solução funciona

- [Catálogo](Catalogo/): um dicionário indexa produtos por SKU e uma árvore AVL organiza as categorias. O menu permite cadastrar produtos, consultar o catálogo e alterar o estoque.
- [Logística](Logistica/): pedidos confirmados entram em uma fila de despacho; uma lista duplamente encadeada permite percorrer e reorganizar os pacotes de cada rota; uma pilha guarda os endereços visitados. O Merge Sort ordena a exibição sem mudar a ordem da rota.
- [Modelos](Modelos/): definem produtos, pedidos e rotas de entrega. Ao confirmar um pedido, o estoque é baixado; cancelar um pacote na rota devolve os itens ao estoque.

## Como executar

Com o SDK do .NET 10, a partir da raiz do repositório:

```sh
cd csharp/projetos/sistema-logistico
dotnet run --project src.csproj
```

O build copia [`produtos_catalogo.csv`](produtos_catalogo.csv), com 100 produtos, para a pasta de saída (`bin/Debug/net10.0` no build padrão). O estoque começa em zero no catálogo original: use **Gerenciar estoque** para abastecer um SKU antes de criar um pedido. O programa grava as alterações nessa cópia do CSV; a fila e as rotas ficam em memória. O arquivo local `log_logistica.txt` registra as operações e não faz parte do repositório.
