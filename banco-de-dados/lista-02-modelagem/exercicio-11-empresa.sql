CREATE SCHEMA IF NOT EXISTS ex11;

CREATE TABLE ex11.departamento (
    codigo                VARCHAR(10)  PRIMARY KEY,
    nome                  VARCHAR(120) NOT NULL UNIQUE
);

CREATE TABLE ex11.empregado (
    matricula             VARCHAR(20)  PRIMARY KEY,
    nome                  VARCHAR(150) NOT NULL,
    endereco              VARCHAR(250) NOT NULL,
    salario               NUMERIC(12,2) NOT NULL CHECK (salario >= 0),
    sexo                  VARCHAR(20)  NOT NULL,
    data_nascimento       DATE         NOT NULL,
    codigo_departamento   VARCHAR(10),
    matricula_supervisor  VARCHAR(20),
    CONSTRAINT fk_empregado_departamento
        FOREIGN KEY (codigo_departamento)
        REFERENCES ex11.departamento (codigo)
        ON UPDATE CASCADE ON DELETE SET NULL,
    CONSTRAINT fk_empregado_supervisor
        FOREIGN KEY (matricula_supervisor)
        REFERENCES ex11.empregado (matricula)
        ON UPDATE CASCADE ON DELETE SET NULL,
    CONSTRAINT ck_nao_auto_supervisiona
        CHECK (matricula_supervisor IS NULL
               OR matricula_supervisor <> matricula)
);

ALTER TABLE ex11.departamento
    ADD COLUMN matricula_chefe VARCHAR(20) NOT NULL,
    ADD COLUMN data_inicio_chefia DATE NOT NULL,
    ADD CONSTRAINT uq_departamento_chefe UNIQUE (matricula_chefe),
    ADD CONSTRAINT fk_departamento_chefe
        FOREIGN KEY (matricula_chefe)
        REFERENCES ex11.empregado (matricula)
        ON UPDATE CASCADE ON DELETE RESTRICT;

CREATE TABLE ex11.departamento_localidade (
    codigo_departamento   VARCHAR(10)  NOT NULL,
    cidade                VARCHAR(120) NOT NULL,
    PRIMARY KEY (codigo_departamento, cidade),
    CONSTRAINT fk_localidade_departamento
        FOREIGN KEY (codigo_departamento)
        REFERENCES ex11.departamento (codigo)
        ON UPDATE CASCADE ON DELETE CASCADE
);

CREATE TABLE ex11.projeto (
    codigo                VARCHAR(15)  PRIMARY KEY,
    nome                  VARCHAR(150) NOT NULL,
    cidade                VARCHAR(120) NOT NULL,
    codigo_departamento   VARCHAR(10)  NOT NULL,
    CONSTRAINT fk_projeto_departamento
        FOREIGN KEY (codigo_departamento)
        REFERENCES ex11.departamento (codigo)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE ex11.trabalha_em (
    matricula_empregado   VARCHAR(20) NOT NULL,
    codigo_projeto        VARCHAR(15) NOT NULL,
    horas_semana          NUMERIC(5,2) NOT NULL
        CHECK (horas_semana > 0 AND horas_semana <= 168),
    PRIMARY KEY (matricula_empregado, codigo_projeto),
    CONSTRAINT fk_trabalha_empregado
        FOREIGN KEY (matricula_empregado)
        REFERENCES ex11.empregado (matricula)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_trabalha_projeto
        FOREIGN KEY (codigo_projeto)
        REFERENCES ex11.projeto (codigo)
        ON UPDATE CASCADE ON DELETE CASCADE
);

CREATE TABLE ex11.dependente (
    matricula_empregado   VARCHAR(20)  NOT NULL,
    nome                  VARCHAR(150) NOT NULL,
    data_nascimento       DATE         NOT NULL,
    sexo                  VARCHAR(20)  NOT NULL,
    grau_parentesco       VARCHAR(60)  NOT NULL,
    PRIMARY KEY (matricula_empregado, nome, data_nascimento),
    CONSTRAINT fk_dependente_empregado
        FOREIGN KEY (matricula_empregado)
        REFERENCES ex11.empregado (matricula)
        ON UPDATE CASCADE ON DELETE CASCADE
);

CREATE INDEX ix_empregado_departamento
    ON ex11.empregado (codigo_departamento);
CREATE INDEX ix_empregado_supervisor
    ON ex11.empregado (matricula_supervisor);
CREATE INDEX ix_projeto_departamento
    ON ex11.projeto (codigo_departamento);
