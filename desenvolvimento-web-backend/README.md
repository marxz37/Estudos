# Desenvolvimento Web Back-End

Exercícios de consumo e implementação de APIs, além de práticas de React e SQL da disciplina. O código foi recuperado das entregas; os PDFs e as capturas de tela não foram incluídos.

| Exercício | Objetivo e solução |
| --- | --- |
| [Área do triângulo](react-area-triangulo/App.jsx) | Ler base e altura em um componente React e calcular `base × altura / 2` quando o botão é acionado. A solução guarda os valores e o resultado com `useState`. É um componente para usar em um projeto React. |
| [AP10 — Consumo de API com React e fetch](ap10-react-fetch/) | Listar, cadastrar, editar e excluir usuários do JSONPlaceholder. A solução usa GET, POST, PATCH, PUT e DELETE, verifica `response.ok` e apresenta estados de carregamento, erro e lista vazia. O serviço simula as alterações; a interface atualiza a lista localmente. |
| [AP11 — React, Axios e JSON Server](ap11-react-axios/) | Implementar uma galeria com dez fotos iniciais. A solução separa o cliente Axios dos componentes e usa GET para listar, POST para cadastrar, PATCH para editar o título e DELETE para excluir. As fotos usam URLs de exemplo; não há imagens armazenadas no repositório. |
| [AP12 — API de continentes com Node.js](ap12-api-continentes/) | Implementar rotas REST para continentes usando o módulo `http` do Node.js e separar o roteamento do controlador. A entrega traz o servidor e os dados iniciais, mas não inclui o arquivo do controlador; é uma versão parcial e não roda sozinha. |
| [Loja em MySQL](mysql-loja/loja.sql) | Criar categorias e produtos, relacioná-los por chave estrangeira e consultar o catálogo com `INNER JOIN`. O script preserva as tabelas, restrições e dados de exemplo; o provisionamento de usuário e senha não foi incluído. Execute somente em um ambiente MySQL de testes. |

## Como executar as práticas de React

Na pasta da AP10, execute `npm install` e `npm run dev`.

Na pasta da AP11, copie `.env.example` para `.env` e execute `npm install`. Inicie `npm run server` em um terminal e `npm run dev` em outro. Use `npm run check:db` para verificar os dados e, com o servidor parado, `npm run reset:db` para restaurar as dez fotos iniciais.

O ponto de entrada HTML foi incluído para abrir as práticas no Vite. As entregas que continham apenas evidências, como a AT12 de Express e MySQL, não foram reimplementadas.
