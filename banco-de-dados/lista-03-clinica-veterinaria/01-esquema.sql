/* Lógico_1_corrigido: */

CREATE TABLE Cliente (
    endereco VARCHAR(255),
    nome VARCHAR(100),
    id_cliente INTEGER PRIMARY KEY
);

CREATE TABLE Animal (
    id_animal INTEGER PRIMARY KEY,
    nome VARCHAR(100),
    sexo VARCHAR(20),
    id_cliente INTEGER,
    id_especie INTEGER
);

CREATE TABLE Especie (
    nome VARCHAR(80),
    id_especie INTEGER PRIMARY KEY
);

CREATE TABLE Tratamento (
    status VARCHAR(30),
    descricao VARCHAR(500),
    id_tratamento INTEGER PRIMARY KEY,
    data_fim DATE,
    data_inicio DATE,
    id_animal INTEGER
);

CREATE TABLE Consulta (
    id_consulta INTEGER PRIMARY KEY,
    tipo_consulta VARCHAR(40),
    resumo VARCHAR(1000),
    data_hora TIMESTAMP,
    id_tratamento INTEGER,
    CRMV VARCHAR(20)
);

CREATE TABLE Veterinario (
    nome VARCHAR(100),
    CRMV VARCHAR(20) PRIMARY KEY
);

CREATE TABLE Exame (
    id_exame INTEGER PRIMARY KEY,
    data_solicitacao DATE,
    resultado VARCHAR(1000),
    status VARCHAR(30),
    tipo VARCHAR(80),
    id_consulta INTEGER
);

CREATE TABLE telefone (
    telefone_PK INTEGER PRIMARY KEY,
    telefone VARCHAR(20),
    id_cliente INTEGER
);

ALTER TABLE Animal ADD CONSTRAINT FK_Animal_2
    FOREIGN KEY (id_cliente)
    REFERENCES Cliente (id_cliente);

ALTER TABLE Animal ADD CONSTRAINT FK_Animal_3
    FOREIGN KEY (id_especie)
    REFERENCES Especie (id_especie);

ALTER TABLE Tratamento ADD CONSTRAINT FK_Tratamento_2
    FOREIGN KEY (id_animal)
    REFERENCES Animal (id_animal);

ALTER TABLE Consulta ADD CONSTRAINT FK_Consulta_2
    FOREIGN KEY (id_tratamento)
    REFERENCES Tratamento (id_tratamento);

ALTER TABLE Consulta ADD CONSTRAINT FK_Consulta_3
    FOREIGN KEY (CRMV)
    REFERENCES Veterinario (CRMV);

ALTER TABLE Exame ADD CONSTRAINT FK_Exame_2
    FOREIGN KEY (id_consulta)
    REFERENCES Consulta (id_consulta);

ALTER TABLE telefone ADD CONSTRAINT FK_telefone_2
    FOREIGN KEY (id_cliente)
    REFERENCES Cliente (id_cliente);
