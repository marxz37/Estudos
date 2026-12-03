CREATE DATABASE IF NOT EXISTS loja_db

  CHARACTER SET utf8mb4

  COLLATE utf8mb4_unicode_ci;

USE loja_db;

CREATE TABLE IF NOT EXISTS categorias (

  id INT AUTO_INCREMENT PRIMARY KEY,

  nome VARCHAR(100) NOT NULL UNIQUE

) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS produtos (

  id INT AUTO_INCREMENT PRIMARY KEY,

  nome VARCHAR(150) NOT NULL,

  preco DECIMAL(10,2) NOT NULL,

  estoque INT NOT NULL DEFAULT 0,
  categoria_id INT NOT NULL,

  CONSTRAINT chk_preco CHECK (preco >= 0),

  CONSTRAINT chk_estoque CHECK (estoque >= 0),

  CONSTRAINT fk_produtos_categorias

    FOREIGN KEY (categoria_id) REFERENCES categorias(id)

    ON UPDATE RESTRICT ON DELETE RESTRICT

) ENGINE=InnoDB;

INSERT INTO categorias (nome) VALUES

  ('Informática'), ('Acessórios'), ('Escritório');

INSERT INTO produtos (nome, preco, estoque, categoria_id) VALUES

  ('Notebook', 3500.00, 10, 1),

  ('Mouse', 80.00, 25, 2),

  ('Teclado', 150.00, 20, 2);

  SELECT p.id, p.nome, p.preco, p.estoque,

       c.id AS categoria_id, c.nome AS categoria

FROM produtos AS p
INNER JOIN categorias AS c ON c.id = p.categoria_id

ORDER BY p.id;
