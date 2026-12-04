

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

-- Jogadores de exemplo 
INSERT INTO Jogadores (Nome, Idade, `Time`, Camisa) VALUES
    ('Carlos Silva',   22, 'Tigres', 10),
    ('Rafael Souza',   25, 'Falcões', 23),
    ('Bruno Oliveira', 19, 'Tigres', 7);

SELECT * FROM Jogadores;



-- Cadastrar:
-- INSERT INTO Jogadores

-- Buscar:
-- SELECT FROM Jogadores

-- Alterar:
-- UPDATE Jogadores SET

-- Excluir:
-- DELETE FROM Jogadores 
