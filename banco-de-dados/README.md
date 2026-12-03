# Banco de dados

Exercícios de modelagem relacional e SQL em PostgreSQL. Os scripts contêm a solução e, na Lista 03, os diagramas originais mostram como o modelo chegou ao esquema de tabelas.

## Lista 02 — Modelagem

| Exercício | Objetivo e solução |
| --- | --- |
| [01 — Modelo acadêmico](lista-02-modelagem/exercicio-01-escola.sql) | Modelar alunos, disciplinas, professores, turmas, matrículas e notas. A solução usa o esquema `ex01`, chaves compostas para identificar turmas e matrículas, e restrições para preservar as relações e validar os dados. |
| [11 — Modelo empresarial](lista-02-modelagem/exercicio-11-empresa.sql) | Modelar departamentos, empregados, projetos e dependentes. A solução usa o esquema `ex11`, uma chave estrangeira autorreferente para a supervisão e a tabela `trabalha_em` para relacionar empregados a projetos. |

## Lista 03 — Clínica veterinária

### Diagramas

- [Modelo conceitual (PNG)](lista-03-clinica-veterinaria/diagramas/modelo-conceitual.png): mostra as entidades, os relacionamentos e suas cardinalidades.
- [Modelo lógico (PNG)](lista-03-clinica-veterinaria/diagramas/modelo-logico.png): mostra as oito tabelas e as chaves do esquema. O script SQL abaixo traz os nomes e tipos completos dos campos.

### Scripts

- [01 — Esquema](lista-03-clinica-veterinaria/01-esquema.sql): define oito tabelas para clientes, telefones, animais, espécies, tratamentos, consultas, veterinários e exames, com as respectivas chaves estrangeiras.
- [02 — Dados de teste](lista-03-clinica-veterinaria/02-dados-de-teste.sql): povoa as tabelas em uma transação. As inserções ignoram chaves já presentes com `ON CONFLICT DO NOTHING`.
- [03 — Consultas](lista-03-clinica-veterinaria/03-consultas.sql): resolve 14 itens com operações de conjunto, junções e agregações. O objetivo de cada consulta aparece no próprio SQL.

Para testar a Lista 02, execute os scripts em um banco descartável. Para a Lista 03, execute os três arquivos em ordem, no mesmo banco de testes, usando o pgAdmin ou o `psql` com `-v ON_ERROR_STOP=1`.
