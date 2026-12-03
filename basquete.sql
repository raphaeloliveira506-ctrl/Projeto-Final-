-- =============================================
--  SISTEMA DE JOGADORES DE BASQUETE - MySQL
--  Execute este arquivo no MySQL Workbench
-- =============================================

CREATE DATABASE IF NOT EXISTS basquete
    CHARACTER SET utf8mb4;

USE basquete;

CREATE TABLE IF NOT EXISTS Jogadores (
    Id     INT AUTO_INCREMENT PRIMARY KEY,
    Nome   VARCHAR(100) NOT NULL,
    Idade  INT          NOT NULL,
    `Time` VARCHAR(100) NOT NULL,
    Camisa INT          NOT NULL
);

-- Jogadores de exemplo (se executar o script de novo, eles se repetem)
INSERT INTO Jogadores (Nome, Idade, `Time`, Camisa) VALUES
    ('Carlos Silva',   22, 'Tigres', 10),
    ('Rafael Souza',   25, 'Falcões', 23),
    ('Bruno Oliveira', 19, 'Tigres', 7);

SELECT * FROM Jogadores;

-- ---------------------------------------------
-- Comandos que o sistema usa (apenas exemplos,
-- estão comentados para não executar sozinhos)
-- ---------------------------------------------

-- Cadastrar:
-- INSERT INTO Jogadores (Nome, Idade, `Time`, Camisa) VALUES ('Lucas Lima', 21, 'Falcões', 5);

-- Buscar:
-- SELECT * FROM Jogadores WHERE Nome LIKE '%Carlos%' OR `Time` LIKE '%Carlos%';

-- Alterar:
-- UPDATE Jogadores SET Idade = 23, Camisa = 11 WHERE Id = 1;

-- Excluir:
-- DELETE FROM Jogadores WHERE Id = 1;
