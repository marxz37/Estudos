-- a) União de conjuntos (UNION)
-- Descrição: Retorna o ID e o nome dos clientes que possuem cães reunidos aos clientes que possuem tratamentos registrados para seus animais.

SELECT c.id_cliente, c.nome
FROM cliente c
JOIN animal a ON c.id_cliente = a.id_cliente
JOIN especie e ON a.id_especie = e.id_especie
WHERE e.nome = 'Cão'
UNION
SELECT c.id_cliente, c.nome
FROM cliente c
JOIN animal a ON c.id_cliente = a.id_cliente
JOIN tratamento t ON a.id_animal = t.id_animal;

-- b) Interseção de conjuntos (INTERSECT)
-- Descrição: Retorna o ID e o nome dos clientes que possuem animais cadastrados com espécie e que também possuem telefone cadastrado.

SELECT c.id_cliente, c.nome
FROM cliente c
JOIN animal a ON c.id_cliente = a.id_cliente
JOIN especie e ON a.id_especie = e.id_especie
INTERSECT
SELECT c.id_cliente, c.nome
FROM cliente c
JOIN telefone t ON c.id_cliente = t.id_cliente
JOIN animal a ON c.id_cliente = a.id_cliente;

-- c) Diferença de conjuntos (EXCEPT)
-- Descrição: Retorna os clientes que possuem animais cadastrados com espécie, mas cujos animais não possuem consultas vinculadas a tratamentos.

SELECT c.id_cliente, c.nome
FROM cliente c
JOIN animal a ON c.id_cliente = a.id_cliente
JOIN especie e ON a.id_especie = e.id_especie
EXCEPT
SELECT c.id_cliente, c.nome
FROM cliente c
JOIN animal a ON c.id_cliente = a.id_cliente
JOIN tratamento t ON a.id_animal = t.id_animal
JOIN consulta co ON t.id_tratamento = co.id_tratamento;

-- d) Junção interna / equijunção (INNER JOIN)
-- Descrição: Exibe o nome do cliente, o nome do animal e o nome da espécie correspondente para todos os animais cadastrados.

SELECT c.nome AS cliente, a.nome AS animal, e.nome AS especie
FROM cliente c
INNER JOIN animal a ON c.id_cliente = a.id_cliente
INNER JOIN especie e ON a.id_especie = e.id_especie;

-- e) Junção Theta (Theta Join)
-- Descrição: Retorna o nome do animal, o tipo da consulta e o tipo do exame solicitados estritamente após a data de início do tratamento (>).

SELECT a.nome AS animal, c.tipo_consulta, ex.tipo AS exame, ex.data_solicitacao
FROM animal a
JOIN tratamento t ON a.id_animal = t.id_animal
JOIN consulta c ON t.id_tratamento = c.id_tratamento
JOIN exame ex ON c.id_consulta = ex.id_consulta AND ex.data_solicitacao > t.data_inicio;

-- f) Junção natural (NATURAL JOIN)
-- Descrição: Relaciona automaticamente animais, tratamentos e consultas utilizando as colunas de nomes idênticos (id_animal e id_tratamento).

SELECT id_animal, id_tratamento, tipo_consulta, resumo
FROM animal
NATURAL JOIN tratamento
NATURAL JOIN consulta;

-- g) Junção externa à esquerda (LEFT JOIN)
-- Descrição: Lista todos os clientes cadastrados, trazendo seus animais e tratamentos correspondentes, preservando os clientes sem animais/tratamentos.

SELECT c.nome AS cliente, a.nome AS animal, t.descricao AS tratamento
FROM cliente c
LEFT JOIN animal a ON c.id_cliente = a.id_cliente
LEFT JOIN tratamento t ON a.id_animal = t.id_animal;

-- h) Junção externa à direita (RIGHT JOIN)
-- Descrição: Traz todos os tratamentos cadastrados e seus respectivos animais e espécies, preservando os registros do lado direito da junção.

SELECT e.nome AS especie, a.nome AS animal, t.descricao AS tratamento
FROM especie e
RIGHT JOIN animal a ON e.id_especie = a.id_especie
RIGHT JOIN tratamento t ON a.id_animal = t.id_animal;

-- i) Junção externa completa / total (FULL OUTER JOIN)
-- Descrição: Exibe o relacionamento completo entre clientes, animais e tratamentos, incluindo registros sem correspondência em ambas as tabelas.

SELECT c.nome AS cliente, a.nome AS animal, t.descricao AS tratamento
FROM cliente c
FULL JOIN animal a ON c.id_cliente = a.id_cliente
FULL JOIN tratamento t ON a.id_animal = t.id_animal;

-- l.1) Agrupamento com COUNT
-- Descrição: Exibe a quantidade total de animais cadastrados agrupados por cliente e por espécie.

SELECT c.nome AS cliente, e.nome AS especie, COUNT(a.id_animal) AS total_animais
FROM cliente c
JOIN animal a ON c.id_cliente = a.id_cliente
JOIN especie e ON a.id_especie = e.id_especie
GROUP BY c.nome, e.nome;

-- l.2) Agrupamento com AVG e HAVING (1º HAVING)
-- Descrição: Calcula a média de duração em dias dos tratamentos concluídos por cliente e espécie, exibindo apenas as médias maiores ou iguais a zero.

SELECT c.nome AS cliente, e.nome AS especie, AVG(t.data_fim - t.data_inicio) AS media_dias_tratamento
FROM cliente c
JOIN animal a ON c.id_cliente = a.id_cliente
JOIN especie e ON a.id_especie = e.id_especie
JOIN tratamento t ON a.id_animal = t.id_animal
WHERE t.data_fim IS NOT NULL
GROUP BY c.nome, e.nome
HAVING AVG(t.data_fim - t.data_inicio) >= 0;

-- l.3) Agrupamento com MAX e HAVING (2º HAVING)
-- Descrição: Exibe a data e hora da última consulta realizada para cada par de cliente e veterinário, filtrando apenas aqueles com pelo menos 1 consulta.

SELECT c.nome AS cliente, v.nome AS veterinario, MAX(co.data_hora) AS ultima_consulta
FROM cliente c
JOIN animal a ON c.id_cliente = a.id_cliente
JOIN tratamento t ON a.id_animal = t.id_animal
JOIN consulta co ON t.id_tratamento = co.id_tratamento
JOIN veterinario v ON co.crmv = v.crmv
GROUP BY c.nome, v.nome
HAVING COUNT(co.id_consulta) >= 1;

-- l.4) Agrupamento com MIN
-- Descrição: Identifica o menor código ID de exame registrado para cada espécie de animal e veterinário responsável.

SELECT e.nome AS especie, v.nome AS veterinario, MIN(ex.id_exame) AS menor_id_exame
FROM especie e
JOIN animal a ON e.id_especie = a.id_especie
JOIN tratamento t ON a.id_animal = t.id_animal
JOIN consulta c ON t.id_tratamento = c.id_tratamento
JOIN veterinario v ON c.crmv = v.crmv
JOIN exame ex ON c.id_consulta = ex.id_consulta
GROUP BY e.nome, v.nome;

-- l.5) Agrupamento com SUM
-- Descrição: Calcula o somatório total de dias acumulados em tratamentos concluídos para cada cliente e espécie de animal.

SELECT c.nome AS cliente, e.nome AS especie, SUM(t.data_fim - t.data_inicio) AS soma_dias_tratamento
FROM cliente c
JOIN animal a ON c.id_cliente = a.id_cliente
JOIN especie e ON a.id_especie = e.id_especie
JOIN tratamento t ON a.id_animal = t.id_animal
WHERE t.data_fim IS NOT NULL
GROUP BY c.nome, e.nome;
