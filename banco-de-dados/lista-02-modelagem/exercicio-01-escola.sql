CREATE SCHEMA IF NOT EXISTS ex01;

CREATE TABLE ex01.departamento (
    codigo              VARCHAR(10)  PRIMARY KEY,
    nome                VARCHAR(120) NOT NULL UNIQUE,
    predio              VARCHAR(80)  NOT NULL,
    numero_sala         VARCHAR(20)  NOT NULL,
    telefone            VARCHAR(25),
    faculdade           VARCHAR(120) NOT NULL
);

CREATE TABLE ex01.aluno (
    matricula               VARCHAR(20)  PRIMARY KEY,
    numero_identidade       VARCHAR(30)  NOT NULL UNIQUE,
    nome                    VARCHAR(150) NOT NULL,
    endereco_residencial    VARCHAR(250) NOT NULL,
    endereco_comercial      VARCHAR(250),
    telefone_residencial    VARCHAR(25),
    telefone_comercial      VARCHAR(25),
    data_nascimento         DATE         NOT NULL,
    sexo                    VARCHAR(20)  NOT NULL,
    ano_entrada             SMALLINT     NOT NULL
        CHECK (ano_entrada BETWEEN 1900 AND 2200),
    semestre_entrada        SMALLINT     NOT NULL
        CHECK (semestre_entrada IN (1, 2)),
    nivel                   VARCHAR(12)  NOT NULL
        CHECK (nivel IN ('GRADUACAO', 'MESTRADO', 'PHD')),
    codigo_departamento     VARCHAR(10)  NOT NULL,
    CONSTRAINT fk_aluno_departamento
        FOREIGN KEY (codigo_departamento)
        REFERENCES ex01.departamento (codigo)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE ex01.disciplina (
    codigo                  VARCHAR(15)  PRIMARY KEY,
    nome                    VARCHAR(150) NOT NULL,
    descricao               TEXT,
    horas_aula_semestre     SMALLINT     NOT NULL
        CHECK (horas_aula_semestre > 0),
    periodo                 SMALLINT     NOT NULL CHECK (periodo > 0),
    codigo_departamento     VARCHAR(10)  NOT NULL,
    CONSTRAINT fk_disciplina_departamento
        FOREIGN KEY (codigo_departamento)
        REFERENCES ex01.departamento (codigo)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE ex01.professor (
    matricula          VARCHAR(20)  PRIMARY KEY,
    nome               VARCHAR(150) NOT NULL,
    data_nascimento    DATE         NOT NULL,
    data_admissao      DATE         NOT NULL,
    CONSTRAINT ck_professor_datas
        CHECK (data_admissao >= data_nascimento)
);

CREATE TABLE ex01.formacao_professor (
    matricula_professor  VARCHAR(20)  NOT NULL,
    seq_formacao         SMALLINT     NOT NULL CHECK (seq_formacao > 0),
    nome_curso           VARCHAR(150) NOT NULL,
    nivel                VARCHAR(12)  NOT NULL
        CHECK (nivel IN ('GRADUACAO', 'MESTRADO', 'PHD')),
    data_conclusao       DATE         NOT NULL,
    PRIMARY KEY (matricula_professor, seq_formacao),
    CONSTRAINT fk_formacao_professor
        FOREIGN KEY (matricula_professor)
        REFERENCES ex01.professor (matricula)
        ON UPDATE CASCADE ON DELETE CASCADE
);

CREATE TABLE ex01.turma (
    codigo_disciplina     VARCHAR(15) NOT NULL,
    ano                   SMALLINT    NOT NULL CHECK (ano BETWEEN 1900 AND 2200),
    semestre              SMALLINT    NOT NULL CHECK (semestre IN (1, 2)),
    numero_turma          SMALLINT    NOT NULL CHECK (numero_turma > 0),
    matricula_professor   VARCHAR(20) NOT NULL,
    PRIMARY KEY (codigo_disciplina, ano, semestre, numero_turma),
    CONSTRAINT fk_turma_disciplina
        FOREIGN KEY (codigo_disciplina)
        REFERENCES ex01.disciplina (codigo)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_turma_professor
        FOREIGN KEY (matricula_professor)
        REFERENCES ex01.professor (matricula)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE ex01.matricula_turma (
    matricula_aluno       VARCHAR(20) NOT NULL,
    codigo_disciplina     VARCHAR(15) NOT NULL,
    ano                   SMALLINT    NOT NULL,
    semestre              SMALLINT    NOT NULL,
    numero_turma          SMALLINT    NOT NULL,
    PRIMARY KEY (
        matricula_aluno, codigo_disciplina, ano, semestre, numero_turma
    ),
    CONSTRAINT fk_matricula_aluno
        FOREIGN KEY (matricula_aluno)
        REFERENCES ex01.aluno (matricula)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_matricula_turma
        FOREIGN KEY (codigo_disciplina, ano, semestre, numero_turma)
        REFERENCES ex01.turma
            (codigo_disciplina, ano, semestre, numero_turma)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE ex01.nota (
    matricula_aluno       VARCHAR(20) NOT NULL,
    codigo_disciplina     VARCHAR(15) NOT NULL,
    ano                   SMALLINT    NOT NULL,
    semestre              SMALLINT    NOT NULL,
    numero_turma          SMALLINT    NOT NULL,
    seq_nota              SMALLINT    NOT NULL CHECK (seq_nota > 0),
    valor                 NUMERIC(5,2) NOT NULL CHECK (valor >= 0),
    PRIMARY KEY (
        matricula_aluno, codigo_disciplina, ano,
        semestre, numero_turma, seq_nota
    ),
    CONSTRAINT fk_nota_matricula_turma
        FOREIGN KEY (
            matricula_aluno, codigo_disciplina, ano,
            semestre, numero_turma
        )
        REFERENCES ex01.matricula_turma (
            matricula_aluno, codigo_disciplina, ano,
            semestre, numero_turma
        )
        ON UPDATE CASCADE ON DELETE CASCADE
);

CREATE INDEX ix_aluno_departamento
    ON ex01.aluno (codigo_departamento);
CREATE INDEX ix_disciplina_departamento
    ON ex01.disciplina (codigo_departamento);
CREATE INDEX ix_turma_professor
    ON ex01.turma (matricula_professor);
